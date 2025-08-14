using CapaDatosObjetos;
using CapaDeDatosTarjetasCredito;
using CapaDeValidacion;
using System;
using System.Data;
using System.Diagnostics;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TarjetasCredito_PopupTCReqPoliSocio : System.Web.UI.Page
{
    string sError, sProd, sMoneda, sTipoPersona, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;

    const string CODIGO_OPCION = "PopupTCReqPoliSocio";

    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        //string cupoSolicitado = "TARJETA DE CRÉDITO APROBADO POR $" + Request["codigoSocio"].ToString();

        lblcodigoSocio.Text = Request["codigoSocio"].ToString();

        if (!IsPostBack)
        {
            string mensajeError, etiqueta;

            if (lblcodigoSocio.Text != "")
            {
                CargarAnalisisP1();
                CargarAnalisisP2();
            }
            //ImageUrl="~/Images/Calendar_scheduleHS.png"
        }
    }

    void CargarAnalisisP1()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).obtenerAnalisis(lblcodigoSocio.Text, "1",out sError);
            if (sError.Length == 0)
            {
                /* grdRequisitos.DataSource = dt.Tables[0];
                 grdRequisitos.DataBind();*/

                DataTable dtRegistros = new DataTable();
                dtRegistros.Columns.Add(new DataColumn("descripcion_regla", typeof(string)));
                dtRegistros.Columns.Add(new DataColumn("CUMPLE_REGLA", typeof(string)));
                dtRegistros.Columns.Add(new DataColumn("imagen", typeof(string)));


                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {

                    DataRow drow = dtRegistros.NewRow();



                    drow["descripcion_regla"] = dt.Tables[0].Rows[i]["descripcion_regla"].ToString();
                    drow["CUMPLE_REGLA"] = dt.Tables[0].Rows[i]["CUMPLE_REGLA"].ToString();

                    dtRegistros.Rows.Add(drow);

                    grdRequisitos.DataSource = dtRegistros;
                    grdRequisitos.DataBind();

                    //if (dt.Tables[0].Rows[i]["CUMPLE_REGLA"].ToString().Equals("N"))
                    //    ((Image)grdRequisitos.Rows[i].FindControl("Image1")).ImageUrl = "~/Images/cancelar.png";
                    //else
                    //    ((Image)grdRequisitos.Rows[i].FindControl("Image1")).ImageUrl = "~/Images/comprobado.png";
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR MONEDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR REQUISITOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR MONEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR POLITICAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdRequisitos_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (((Label)e.Row.FindControl("lblCumpleReglaGRD")).Text == "N")            
                ((Image)e.Row.FindControl("Image1")).ImageUrl = "~/Images/cancelar.png";
            else
                ((Image)e.Row.FindControl("Image1")).ImageUrl = "~/Images/comprobado.png";
        }
    }

    void CargarAnalisisP2()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).obtenerAnalisis(lblcodigoSocio.Text, "2", out sError);
            if (sError.Length == 0)
            {
                /* grdRequisitos.DataSource = dt.Tables[0];
                 grdRequisitos.DataBind();*/

                DataTable dtRegistros = new DataTable();
                dtRegistros.Columns.Add(new DataColumn("descripcion_regla", typeof(string)));
                dtRegistros.Columns.Add(new DataColumn("CUMPLE_REGLA", typeof(string)));
                dtRegistros.Columns.Add(new DataColumn("imagen", typeof(string)));


                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {

                    DataRow drow = dtRegistros.NewRow();



                    drow["descripcion_regla"] = dt.Tables[0].Rows[i]["descripcion_regla"].ToString();
                    drow["CUMPLE_REGLA"] = dt.Tables[0].Rows[i]["CUMPLE_REGLA"].ToString();

                    dtRegistros.Rows.Add(drow);

                    grdPoliticas.DataSource = dtRegistros;
                    grdPoliticas.DataBind();

                    //if (dt.Tables[0].Rows[i]["CUMPLE_REGLA"].ToString().Equals("N"))
                    //    ((Image)grdRequisitos.Rows[i].FindControl("Image1")).ImageUrl = "~/Images/cancelar.png";
                    //else
                    //    ((Image)grdRequisitos.Rows[i].FindControl("Image1")).ImageUrl = "~/Images/comprobado.png";
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR MONEDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR MONEDA");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR MONEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR MONEDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdPoliticas_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (((Label)e.Row.FindControl("lblCumpleReglaGRD")).Text == "N")
                ((Image)e.Row.FindControl("Image1")).ImageUrl = "~/Images/cancelar.png";
            else
                ((Image)e.Row.FindControl("Image1")).ImageUrl = "~/Images/comprobado.png";
        }
    }

    protected void cmdCerrar_Click(object sender, EventArgs e)
    {
        try
        {
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + lblcodigoSocio.Text + "','" + "Validacion" + "');</script>", false);
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            // Los datos separados de nuestra excepción 
            // se encuentran en la variable frame.

            //Obtener el nombre de archivo
            string fileName = frame.GetFileName();

            //Obtener el nombre del método
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;

            //Obtener el número de línea
            int linea = frame.GetFileLineNumber();

            //Obtener el número de columna
            int columna = frame.GetFileColumnNumber();

            //Obtener código del error
            int codigo = frame.GetHashCode();


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  LISTA CRÉDITOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  LISTA CRÉDITOS");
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
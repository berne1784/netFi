using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosBilletera;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class BilleteraElectronica_AdministradorBilletera : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ADMIN_MANT_COMERCIOS";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(btnSI1_Click);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            int anio = Int16.Parse(System.DateTime.Now.ToString("yyyy")) + 1;
            


        }
    }

    private void metodoBuscarInstitucion() {

        try
        {
            if (String.IsNullOrEmpty(rblTipoBusqueda.SelectedValue)) {
                OKMessageBox1.ShowMessage("Debe seleccionar una opción de búsqueda");
                return;
            }
            System.Data.DataSet ds = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).BUsquedaInsBilletera(rblTipoBusqueda.SelectedValue, txtFiltro.Text,
                                                                                                      out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    int indice = 0;
                    DataTable dt2 = new DataTable();
                    foreach (DataColumn dc in ds.Tables[0].Columns) dt2.Columns.Add(dc.ColumnName);

                    dt2.Columns.Add("imagen_logo64", typeof(System.String));
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        dt2.ImportRow(dr);

                        lblCodigoInstitucion.Text = ds.Tables[0].Rows[indice]["CODIGO_INSTITUCION"].ToString();
                        lblEstado.Text = ds.Tables[0].Rows[indice]["ESTADO"].ToString();

                        var logo_tmp = ds.Tables[0].Rows[indice]["IMAGEN_LOGO"];
                        if (logo_tmp != null && logo_tmp != DBNull.Value)
                        {
                            Byte[] bytes = ((byte[])ds.Tables[0].Rows[indice]["IMAGEN_LOGO"]);
                            string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                            dt2.Rows[indice]["imagen_logo64"] = base64String;
                        }
                        indice++;
                    }

                    grdInstitucionesBilletera.DataSource = dt2; // ds.Tables[0];
                    grdInstitucionesBilletera.DataBind();
                    div_table_inst.Visible = true;


                    if (ds.Tables[0].Rows.Count > 0 && ds.Tables[0].Rows.Count <= 5)
                    {
                        div_table_inst_scroll.Attributes["style"] = String.Format("overflow-y: scroll; height: {0}px;", ds.Tables[0].Rows.Count * 25 + 50);
                    }
                    else if (ds.Tables[0].Rows.Count > 5)
                    {
                        div_table_inst_scroll.Attributes["style"] = "overflow-y: scroll; height: 280px;";
                    }
                    HttpContext.Current.Session["modificado"] = "F";
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: INSTITUCIONES", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: INSTITUCIONES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR INSTITUCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR INSTITUCIONES");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR INSTITUCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                //OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR INSTITUCIONES");
                OKMessageBox1.ShowMessage(sMensajeAUDI + "---" + linea, "Exception : BUSCAR INSTITUCIONES");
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
        metodoBuscarInstitucion();
    }

    private void btnSI1_Click(object sender, EventArgs args)
    {
        string sCodigoInsOUT, sMensaje, sMensajeError, sEtiqueta;

        try
        {
            if (lblCodigoInstitucion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede eliminar debido a que no existe el código de la Institución.");
                return;
            }
            if (lblEstado.Text.Equals("I")) {
                OKMessageBox1.ShowMessage("No se puede eliminar un código INACTIVO.");
                return;
            }
            if(txtObservacion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Debe ingresar una observación");
                return;
            }

       

            DataSet dtRepLegal = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("update coopcrea.capta_billelect_institucion set estado = 'I', observacion='"+txtObservacion.Text+"' where codigo_institucion = '" + lblCodigoInstitucion.Text + "'", out sError));
            OKMessageBox1.ShowMessage("CONVENIO INACTIVO");
            btnEliminar.Enabled = false;
            metodoBuscarInstitucion();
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR INSTITUCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR INSTITUCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdInstitucionesBilletera_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de INACTIVAR el convenio?");
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("AdministradorBilletera.aspx");
    }
}
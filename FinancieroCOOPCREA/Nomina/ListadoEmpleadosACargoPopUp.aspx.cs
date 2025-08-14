using System;
using System.Web;
using CapaDeDatosNomina;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeValidacion;
using System.Activities.Expressions;
using System.Activities.Statements;
using System.Windows.Forms;
using CapaDeDatos;

public partial class ListadoEmpleadosACargoPopUp : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ListadoEmpleadoPopUp";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            txtFiltro.Focus();
            grdEmpleados.DataSource = null;
            grdEmpleados.DataBind();
            //ListarEmpleados();
        }
    }

    protected void grdEmpleados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        String estado = e.CommandName;
        if (estado == "seleccionar")
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            int index = int.Parse(e.CommandArgument.ToString());
            GridViewRow row = grdEmpleados.Rows[index];
            //////////////////////////////////////////////
            //for (int i = 0; i < grdEmpleados.Rows.Count; i++)
            //{
            //    grdEmpleados.Rows[i].BackColor = System.Drawing.Color.White;
            //}            
            //grdEmpleados.Rows[index].BackColor = System.Drawing.Color.Aqua;
            //////////////////////////////////////////////


            string sCodigo = row.Cells[4].Text;
            //string mensaje = sCodigo + "^" + ddlTipo.SelectedValue.ToString();
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodigo + "');</script>", false);
        }
    }
    
    void ListarEmpleados()
    {
        string sPVError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsNomina(objGen)).ListarEmpleados(out sError);
            if (sError.Length == 0)
            {
                //if (sPVError.Length == 0)
                //{
                grdEmpleados.DataSource = dt.Tables[0];
                grdEmpleados.DataBind();
                //}
                //else
                //{
                //    OKMessageBox1.ShowMessage(sPVError);
                //}
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR LISTADO EMPLEADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR LISTADO EMPLEADOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTADO EMPLEADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTADO EMPLEADOS");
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

        try
        {
            lblMensaje.Text = "";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];


            DataSet dtDatos = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql(@"select B.CODIGO_CARGO
                                                                                                      FROM SIFV_USUARIOS_SISTEMA A,NOM_EMPLEADOS B
                                                                                                      WHERE A.USU_CEDULA = B.NUMERO_IDENTIFICACION
                                                                                                      AND A.CODIGO_EMPRESA = B.CODIGO_EMPRESA
                                                                                                      AND A.CODIGO_USUARIO = " + ((objUsario)Session["usuarios"]).SCodigoUser.ToString() +
                                                                                                   @" AND A.CODIGO_EMPRESA = 1", out sError));

            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error al recuperar informacion");
                return;
            }

            if (dtDatos.Tables[0].Rows.Count == 0)
            {
                return;
            }

            DataSet dt = (new clsNomina(objGen)).BusquedaEmpleadosACargo(txtFiltro.Text, rblTipoBusqueda.SelectedValue, dtDatos.Tables[0].Rows[0]["CODIGO_CARGO"].ToString(), out sError);
            if (sError.Length == 0)
            {
                if (dt.Tables[0].Rows[0][0].ToString() == "ok")
                {
                    grdEmpleados.DataSource = dt.Tables[1];
                    grdEmpleados.DataBind();
                    lblMensaje.Text = grdEmpleados.Rows.Count + " Registro(s) Encontrado(s)";
                }
                else
                {
                    // OKMessageBox1.ShowMessage(dt.Tables[0].Rows[0][0].ToString(), "MENSAJE BD : BUSCA EMPLEADOS");

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCA EMPLEADOS", dt.Tables[0].Rows[0][0].ToString(), out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCA EMPLEADOS");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCA EMPLEADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCA EMPLEADOS");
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
            lblMensaje.Text = "" + ex;
        }

    }
}
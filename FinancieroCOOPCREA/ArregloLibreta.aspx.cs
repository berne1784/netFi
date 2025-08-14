using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Data;
using CapaDeValidacion;

public partial class ArregloLibreta : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "B30_F_PAR_ARREGLA_LIBRETAS";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            CargarProducto();
        }

    }

    private void CargarDatos()
    {
        try
        {
            string Mensaje;
            DataSet dt = (new clsEstadoCuenta((objGeneral)Session["servidor"])).CargarDatosSocios(
                         ((objUsario)Session["usuarios"]).SCodigoEmp, "1", "1", txtCodProducto.Text, txtNumCuenta.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,out Mensaje, out sError);
            if (sError.Length == 0)
            {
                if (dt.Tables[0].Rows.Count != 0)
                {
                    txtNomSocio.Text = dt.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString();
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGA DATOS SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGA DATOS SOCIO");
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
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGA DATOS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGA DATOS SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarProducto()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsInformacion(objGen)).CargarProducto_estcue(objUse.SCodigoUser, "1", "1", objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlProductos.DataTextField = "descripcion";
                ddlProductos.DataValueField = "codigo_producto";
                ddlProductos.DataSource = dt.Tables[0];
                ddlProductos.DataBind();
                ddlProductos_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGA PRODUCTO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGA PRODUCTO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGA PRODUCTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGA PRODUCTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarMovimientos()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt2 = (new clsInformacion(objGen)).devuelveMovimientosReimp(objUse.SCodigoEmp, "1", txtCodProducto.Text, txtNumCuenta.Text, txtNumLibreta.Text, out sError);
            if (sError.Length == 0)
            {
                grdLibreta.DataSource = dt2.Tables[0];
                grdLibreta.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DEVUELVE MOVIMIENTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DEVUELVE MOVIMIENTOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DEVUELVE MOVIMIENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DEVUELVE MOVIMIENTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void Arreglar()
    {
            objUsario objUse = (objUsario)Session["usuarios"];


            string sMensaje;
            if ((new clsInformacion((objGeneral)Session["servidor"])).GrabarArreglo(objUse.SCodigoEmp, objUse.SCodigoUser, "1",txtCodProducto.Text,txtNumCuenta.Text,"0",txtNumLibreta.Text,"0",out sError))
            {
                if (sError.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Los Datos se Guardaron...");
                }
                else
                {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR AREGLO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR AREGLO");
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
    protected void ddlProductos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodProducto.Text = ddlProductos.SelectedValue.ToString();
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        CargarDatos();
    }
    protected void btnCargarLibretas_Click(object sender, EventArgs e)
    {

        try
        {
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarHistLibreta("1", txtCodProducto.Text, txtNumCuenta.Text, out sError);
            if (sError.Length == 0)
            {
                grdNumLibretas.DataSource = dt.Tables[0];
                grdNumLibretas.DataBind();
                ModalPopupExtender3.Show();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR LIBRETAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR LIBRETAS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR LIBRETAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR LIBRETAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdNumLibretas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sNumeroLibreta = ((Label)grdNumLibretas.Rows[rowNum].FindControl("lblNumLibreta")).Text;

                DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarMovimientosLibreta("1", txtCodProducto.Text, txtNumCuenta.Text, sNumeroLibreta, out sError);
                txtNumLibreta.Text = sNumeroLibreta;
                grdLibreta.DataSource = dt.Tables[0];
                grdLibreta.DataBind();
                //grdTransaCheq.DataSource = dt.Tables[0];
                //grdTransaCheq.DataBind();
            }
            catch (Exception ex)
            { }
        }
    }
    protected void txtNumCuenta_TextChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }
    protected void txtNumLibreta_TextChanged(object sender, EventArgs e)
    {
        CargarMovimientos();
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        CargarMovimientos();
    }
    protected void btnArreglar_Click(object sender, EventArgs e)
    {
        Arreglar();
    }
}

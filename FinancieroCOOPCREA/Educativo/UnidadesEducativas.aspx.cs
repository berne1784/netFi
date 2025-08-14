using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosColegios;
using CapaDeValidacion;

public partial class Educativo_UnidadesEducativas : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "MANT_INST_EDUCA";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);        

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            CargarGridView();
        }
    }

    protected void CargarGridView()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsColegios(objGen)).ListaUnidadesEducativas(((objUsario)Session["usuarios"]).SCodigoUser,out sError);

            if(sError.Trim().Length == 0)
            {
                grdListado.DataSource = ds.Tables[0];
                grdListado.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR UNIDADES EDUCATIVAS",sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR UNIDADES EDUCATIVAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch(Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR UNIDADES EDUCATIVAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR UNIDADES EDUCATIVAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void GrabarEliminarDatos(string accion)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        
        try
        {            
            bool b = (new clsColegios(objGen)).mant_unidades_educativas(accion, ((objUsario)Session["usuarios"]).SCodigoUser, txtCodUE.Text, txtNombreUE.Text, txtRepresentanteUE.Text,
                txtCodLug.Text, txtCallePrincipal.Text, txtCalleSecundaria.Text, txtNumcasa.Text, txtSector.Text, txtBarrio.Text,
                txtReferencia.Text, txtRucUE.Text, txtNumCuenta.Text,"1",out sPVError, out sError);

            if(b && sError.Trim().Length == 0)
            {
                if(sPVError.Trim().Length == 0)
                {
                    if(accion == "ELIMINAR")
                    {
                        OKMessageBox1.ShowMessage("Registro eliminado con exito!");                        
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Registro Guardado con exito!");
                    }

                    ibEliminar.Enabled = false;
                    ibGuardar.Enabled = false;

                    CargarGridView();
                }
                else
                {
                
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR ELMINAR UNIDADES EDUCATIVAS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR ELMINAR UNIDADES EDUCATIVAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR ELMINAR UNIDADES EDUCATIVAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR ELMINAR UNIDADES EDUCATIVAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch(Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR ELMINAR UNIDADES EDUCATIVAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRABAR ELMINAR UNIDADES EDUCATIVAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void lnkBuscarLugar_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodL1&nombre=hidNomL1");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('DIR')";
        ModalPopupExtender1.Show();        
    }

    protected void ibGuardar_Click(object sender, ImageClickEventArgs e)
    {
        SINOMessageBox1.ShowMessage("Desea grabar esta informacion?");                
    }

    void omb_SI1ButtonPressed(object sender, EventArgs e)
    {
        if (txtNumCuenta.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Numero de Cuenta..");
            return;
        }
        
        GrabarEliminarDatos("GRABAR");
    }

    void omb_NO1ButtonPressed(object sender, EventArgs e)
    {
        Response.Redirect("unidadeseducativas.aspx", false);        
    }

    protected void ibEliminar_Click(object sender, ImageClickEventArgs e)
    {
        SINOMessageBox2.ShowMessage("Desea eliminar esta informacion?");
    }
    void omb_SI2ButtonPressed(object sender, EventArgs e)
    {
        GrabarEliminarDatos("ELIMINAR");        
    }

    void omb_NO2ButtonPressed(object sender, EventArgs e)
    {
        Response.Redirect("unidadeseducativas.aspx", false);
    }

    protected void ibNuevo_Click(object sender, ImageClickEventArgs e)
    {        
        Response.Redirect("UnidadesEducativas.aspx", false);
    }

    protected void grdListado_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("seleccionar"))
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdListado.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdListado.Rows.Count; i++) { grdListado.Rows[i].BackColor = System.Drawing.Color.White; }
                grdListado.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                txtCodUE.Enabled = false;

                txtCodUE.Text = ((Label)grdListado.Rows[index].FindControl("lblCodU")).Text;
                txtNombreUE.Text = ((Label)grdListado.Rows[index].FindControl("lblNomU")).Text;
                txtRucUE.Text = ((Label)grdListado.Rows[index].FindControl("lblRUCU")).Text;
                txtRepresentanteUE.Text = ((Label)grdListado.Rows[index].FindControl("lblRepresentanteU")).Text;
                txtCodLug.Text = ((Label)grdListado.Rows[index].FindControl("lblLugar")).Text;
                txtCallePrincipal.Text = ((Label)grdListado.Rows[index].FindControl("lblCallePrinc")).Text;
                txtSector.Text = ((Label)grdListado.Rows[index].FindControl("lblSector")).Text;
                txtCalleSecundaria.Text = ((Label)grdListado.Rows[index].FindControl("lblCalleSecu")).Text;
                txtBarrio.Text = ((Label)grdListado.Rows[index].FindControl("lblBarrio")).Text;
                txtNumcasa.Text = ((Label)grdListado.Rows[index].FindControl("lblNumeroCasa")).Text;
                txtReferencia.Text = ((Label)grdListado.Rows[index].FindControl("lblReferencia")).Text;

                ibGuardar.Enabled = true;
                ibEliminar.Enabled = true;

            }
        }
        catch(Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR");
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
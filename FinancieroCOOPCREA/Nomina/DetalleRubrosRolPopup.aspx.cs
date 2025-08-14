using System;
using System.Web;
using CapaDeDatosNomina;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;


public partial class ListadoEmpleadoPopUp : System.Web.UI.Page
{
    string sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        if (!IsPostBack)
        {
            lblEmpresa.Text = Request["empresa"].ToString();
            lblEmpleado.Text = Request["empleado"].ToString();
            lblTipoEmpleado.Text = Request["tipoEmpleado"].ToString();
            lblRol.Text = Request["rol"].ToString();
            lblRubCod.Text = Request["rubCod"].ToString();
            lblDate.Text = Request["fecha"].ToString();

            btnGuardar.Enabled = false;
            grdDetalle.DataSource = null;
            grdDetalle.DataBind();
            ListarDetalle(lblEmpresa.Text, lblEmpleado.Text, lblTipoEmpleado.Text, lblRol.Text, lblRubCod.Text, lblDate.Text);
        }
    }    
   

    void ListarDetalle(string empresa, string empleado, string tipoEmpleado, string tipoRol, string rubCod, string fecha)
    {

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsNomina(objGen)).p_cons_det_rubros_rol(empresa, empleado, tipoEmpleado, tipoRol,
                rubCod, fecha, out sError);
            if (sError.Length == 0)
            {
                if (dt.Tables[1].Rows[0][0].ToString().Equals("ok"))
                {
                    grdDetalle.DataSource = dt.Tables[0];
                    grdDetalle.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(dt.Tables[1].Rows[0][0].ToString(), "ERROR: LISTADO DETALLES RUBROS ROL - Cursor error ");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR: LISTADO DETALLES RUBROS ROL... ");
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTADO DETALLES RUBROS ROL... : ");
        }
    }

    protected void grdDetalle_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        String estado = e.CommandName;
        if (estado == "editar")
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            int index = int.Parse(e.CommandArgument.ToString());
            GridViewRow row = grdDetalle.Rows[index];
            //////////////////////////////////////////////
            for (int i = 0; i < grdDetalle.Rows.Count; i++)
            {
                grdDetalle.Rows[i].BackColor = System.Drawing.Color.White;
            }
            grdDetalle.Rows[index].BackColor = System.Drawing.Color.Yellow;
            //////////////////////////////////////////////

            string ingreso = ((Label)grdDetalle.Rows[index].FindControl("lblCodIng")).Text;
            string fila = ((Label)grdDetalle.Rows[index].FindControl("lblCodFila")).Text;

            lblCodIngre.Text = ingreso;
            lblCodFila.Text = fila;
            lblObservaciones.Text = ((Label)grdDetalle.Rows[index].FindControl("lblObs")).Text;
            lblVal.Text = ((Label)grdDetalle.Rows[index].FindControl("lblValor")).Text;
            lblFec.Text = ((Label)grdDetalle.Rows[index].FindControl("lblFecha")).Text;

            txtValor.Text = lblVal.Text;
            txtFecha.CalendarDate = Convert.ToDateTime(lblFec.Text);
            txtObservacion.Text = lblObservaciones.Text;

            btnGuardar.Enabled = true;


            //string sCodigo = row.Cells[4].Text;
            //string mensaje = sCodigo + "^" + ddlTipo.SelectedValue.ToString();
            //ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodigo + "');</script>", false);
        }

        if (estado == "eliminar")
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];            

            int index = int.Parse(e.CommandArgument.ToString());

            //////////////////////////////////////////////
            for (int i = 0; i < grdDetalle.Rows.Count; i++)
            {
                grdDetalle.Rows[i].BackColor = System.Drawing.Color.White;
            }
            grdDetalle.Rows[index].BackColor = System.Drawing.Color.Yellow;
            //////////////////////////////////////////////


            string ingreso = ((Label)grdDetalle.Rows[index].FindControl("lblCodIng")).Text;
            string fila = ((Label)grdDetalle.Rows[index].FindControl("lblCodFila")).Text;
            lblCodIngre.Text = ingreso;
            lblCodFila.Text = fila;
            lblObservaciones.Text = ((Label)grdDetalle.Rows[index].FindControl("lblObs")).Text;
            lblVal.Text = ((Label)grdDetalle.Rows[index].FindControl("lblValor")).Text;
            lblFec.Text = ((Label)grdDetalle.Rows[index].FindControl("lblFecha")).Text;            

            SINOMessageBox1.ShowMessage("Esta seguro de eliminar este registro?");            
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs e)
    {
        eliminar_rubros_rol();
        ListarDetalle(lblEmpresa.Text, lblEmpleado.Text, lblTipoEmpleado.Text, lblRol.Text, lblRubCod.Text, lblDate.Text);

    }

    void omb_NO1ButtonPressed(object sender, EventArgs e)
    {
        ListarDetalle(lblEmpresa.Text, lblEmpleado.Text, lblTipoEmpleado.Text, lblRol.Text, lblRubCod.Text, lblDate.Text);
    }

    public void modificar_rubros_rol()
    {
        string spverror = "";
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
            bool r = (new clsNomina(objGen)).p_modifica_rubros_rol("M", lblCodIngre.Text, lblCodFila.Text, txtValor.Text, txtFecha.CalendarDateString,
                txtObservacion.Text, out spverror, out sError);

            if(r && sError.Trim().Length == 0)
            {
                if(spverror.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Datos modificados exitosamente");
                }
                else
                {
                    OKMessageBox1.ShowMessage(spverror, "ERROR: BD: MODIFICAR RUBROS ROL");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR: MODIFICAR RUBROS ROL");
            }
        }
        catch(Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "EXCEPTION: ERROR MODIFICAR RUBROS ROL");
        }
    }

    public void eliminar_rubros_rol()
    {
        string spverror = "";
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
            bool r = (new clsNomina(objGen)).p_modifica_rubros_rol("E", lblCodIngre.Text, lblCodFila.Text, lblVal.Text, lblFec.Text,
                lblObservaciones.Text, out spverror, out sError);

            if (r && sError.Trim().Length == 0)
            {
                if (spverror.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Datos eliminados exitosamente");
                }
                else
                {
                    OKMessageBox1.ShowMessage(spverror, "ERROR: BD: MODIFICAR RUBROS ROL (eliminar)");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR: ELIMINAR RUBROS ROL");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "EXCEPTION: ERROR MODIFICAR RUBROS ROL (eliminar)");
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        modificar_rubros_rol();
        btnGuardar.Enabled = false;
        ListarDetalle(lblEmpresa.Text, lblEmpleado.Text, lblTipoEmpleado.Text, lblRol.Text, lblRubCod.Text, lblDate.Text);
        txtValor.Text = "";
        txtObservacion.Text = "";       
    }
}
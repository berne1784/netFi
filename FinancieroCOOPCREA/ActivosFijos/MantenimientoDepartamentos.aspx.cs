using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosActivosFijos;
using CapaDeValidacion;

public partial class ActivosFijos_MantenimientoDepartamentos : System.Web.UI.Page
{
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ACTFIJO_MAN_DEP";

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            txtDescripcion.Focus();
            ListDepartamentos();

            dsActivosFijos.dtUbicacionesDepartamentosDataTable dtUbicaciones = new dsActivosFijos.dtUbicacionesDepartamentosDataTable();
            ViewState.Add("ubicacion", dtUbicaciones);
            grdUbicaciones.DataSource = dtUbicaciones;
            grdUbicaciones.DataBind();

            lblNEWUbic.Text = "NEW";
        }

        divbtnRegresar.Visible = false;
        if (!IsPostBack && Page.Request.QueryString["Activa"] != null)
        {
            divbtnRegresar.Visible = true;
            btnRegresar.Visible = true;
        }
    }

    void ListDepartamentos()
    {
        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaDepartamentos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                grdDepartamentos.DataSource = dt.Tables[0];
                grdDepartamentos.DataBind();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR DEPARTAMENTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: LISTAR DEPARTAMENTOS");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DEPARTAMENTOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR DEPARTAMENTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void ListaUbicaciones(string sCodigoDepatamento,out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaUbicacionesDepartamentos(sCodigoDepatamento,out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    //***DETALLE***
                    dsActivosFijos.dtUbicacionesDepartamentosDataTable dtUbicaciones = new dsActivosFijos.dtUbicacionesDepartamentosDataTable();
                    dtUbicaciones.Merge(dt.Tables[0], true, MissingSchemaAction.Ignore);
                    ViewState.Add("ubicacion", dtUbicaciones);
                    grdUbicaciones.DataSource = dtUbicaciones;
                    grdUbicaciones.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTAR UBICACIONES";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR UBICACIONES";
                sMensajeError = sError;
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR UBICACIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI + " linea - " + linea, "Exception : LISTAR UBICACIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }








        }
    }

    void GrabarEliminar()
    {
        try
        {
            string Codigo;
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            if ((new clsActivosFijos((objGeneral)Session["servidor"])).GuardarDepartamentos(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, lblCodDepartamento.Text, 
                                                                                            txtDescripcion.Text, lblSolicitud.Text,out Codigo , (DataTable)ViewState["ubicacion"], out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (lblSolicitud.Text == "GRABAR")
                    {
                        OKMessageBox1.ShowMessage("Los Datos se Guardaron Exitosamente...");
                        lblCodDepartamento.Text = Codigo;
                        ListDepartamentos();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("La Eliminación del Departamento se Realizo Exitosamente...");                       
                        lblCodDepartamento.Text = null;
                        txtDescripcion.Text = null;
                        lblSolicitud.Text = null;
                        txtDescripcion.Focus();
                        ListDepartamentos();
                    }
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DEPARTAMENTOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DEPARTAMENTOS");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR:GUARDAR DEPARTAMENTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR:GUARDAR DEPARTAMENTOS");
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
           

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DEPARTAMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DEPARTAMENTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        lblSolicitud.Text = null;
        if (lblCodDepartamento.Text.Length != 0)
        {
            lblSolicitud.Text = "ELIMINAR";
            GrabarEliminar();

            ListaUbicaciones(lblCodDepartamento.Text, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
        else
        {
            OKMessageBox1.ShowMessage("No se Encuentra de Codigo de Departamento para la Eliminación...");
        }
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/ActivosFijos/MantenimientoDepartamentos.aspx");
    }

    protected void grdDepartamentos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            string sMensajeError, sEtiqueta;

            try
            {
                for (int i = 0; i < grdDepartamentos.Rows.Count; i++)
                    grdDepartamentos.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdDepartamentos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodDepartamento.Text = ((Label)grdDepartamentos.Rows[rowNum].FindControl("lblCodDepGRD")).Text;
                txtDescripcion.Text = ((Label)grdDepartamentos.Rows[rowNum].FindControl("lblDesDepGRD")).Text;

                ListaUbicaciones(lblCodDepartamento.Text, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                   

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DEPARTAMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DEPARTAMENTOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }

            }
        }
        if (e.CommandName == "eliminar")
        {
            try
            {
                for (int i = 0; i < grdDepartamentos.Rows.Count; i++)
                    grdDepartamentos.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdDepartamentos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodDepartamento.Text = ((Label)grdDepartamentos.Rows[rowNum].FindControl("lblCodDepGRD")).Text;
                txtDescripcion.Text = ((Label)grdDepartamentos.Rows[rowNum].FindControl("lblDesDepGRD")).Text;

                SINOMessageBox1.ShowMessage("¿Esta seguro de **ELIMINAR** el Departamento? <br> <br>" +
                        "<table border=" + "1px" + ">" +
                        "<tr>" +
                            "<td>" +
                                "Codigo" +
                            "</td>" +
                            "<td>" +
                                "Descripción" +
                            "</td>" +
                        "</tr>" +

                        "<tr>" +
                            "<td>" +
                                lblCodDepartamento.Text +
                            "</td>" +
                            "<td>" +
                                txtDescripcion.Text +
                            "</td>" +
                        "</tr>" +
                        "</table>");
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception  : ELIMINAR DEPARTAMENTO");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DEPARTAMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DEPARTAMENTO");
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

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/ActivosFijos/MantenimientoDepartamentos.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        lblSolicitud.Text = null;
        if (txtDescripcion.Text.Length != 0)
        {
            lblSolicitud.Text = "GRABAR";
            GrabarEliminar();

            ListaUbicaciones(lblCodDepartamento.Text, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Descripción del Departamento...");
        }
    }

    protected void btnRegresar_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Seguridades/UsuariosSistema.aspx");
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        if (txtDescripcionUbicacion.Text.Length != 0)
        {
            if (lblNEWUbic.Text == "NEW")
            {
                try
                {
                    DataTable dtDetalle = (DataTable)ViewState["ubicacion"];

                    dtDetalle.Rows.Add("",//--UBIC_CODIGO
                                       txtDescripcionUbicacion.Text//--UBIC_DESCRIPCION
                                       );

                    ViewState["ubicacion"] = dtDetalle;
                    grdUbicaciones.DataSource = dtDetalle;
                    grdUbicaciones.DataBind();

                    txtDescripcionUbicacion.Text = null;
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

                   



                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR NUEVA UBICACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR NUEVA UBICACIÓN");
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
                try
                {
                    int rowNum = Convert.ToInt32(lblNumeroGRID.Text);
                    DataTable dtdetalle = (DataTable)ViewState["ubicacion"];

                    dtdetalle.Rows[rowNum]["UBIC_DESCRIPCION"] = txtDescripcionUbicacion.Text;
                    
                    ViewState["ubicacion"] = dtdetalle;
                    grdUbicaciones.DataSource = dtdetalle;
                    grdUbicaciones.DataBind();

                    lblNEWUbic.Text = "NEW";
                    txtDescripcionUbicacion.Text = null;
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

                   

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ACTUALIZAR UBICACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ACTUALIZAR UBICACIÓN");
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
        else
        {
            OKMessageBox1.ShowMessage("Tiene que completar la información para ingresar le detalle...");
        }
    }

    protected void grdUbicaciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdUbicaciones.Rows.Count; i++)
                    grdUbicaciones.Rows[i].BackColor = System.Drawing.Color.White;


                lblNEWUbic.Text = "MODIFICA";

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdUbicaciones.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroGRID.Text = rowNum.ToString();

                txtDescripcionUbicacion.Text = ((Label)grdUbicaciones.Rows[rowNum].FindControl("lblDescripcionGRDUBIC")).Text;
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

                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR UBICACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR UBICACIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }


            }
        }

        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dtDetalle = (DataTable)ViewState["ubicacion"];
                dtDetalle.Rows.RemoveAt(rowNum);
                ViewState["ubicacion"] = dtDetalle;
                grdUbicaciones.DataSource = dtDetalle;
                grdUbicaciones.DataBind();

                txtDescripcionUbicacion.Text = null;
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR UBICACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR UBICACION");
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosActivosFijos;
using CapaDatosObjetos;
using System.Diagnostics;
using System.Data;
using CapaDeValidacion;

public partial class ActivosFijos_ActCreacionAsignacionSubclaAct : System.Web.UI.Page
{
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ActCreacionAsignacionSubclaAct";



    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            TabContainer1.ActiveTabIndex = 0;

            ListaSubclasificacion(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

            ListaSubclasificacionEstados(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void ListaSubclasificacion(out string sMensajeError , out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaSubclaMantenimiento("T", "", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdListaSubclasificacion.DataSource = ds.Tables[0];
                    grdListaSubclasificacion.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA SUBCLASIFICACIÓN";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA SUBCLASIFICACIÓN";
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA SUBCLASIFICACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA SUBCLASIFICACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ListaSubclasificacionEstados(out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaSubclaMantenimiento("E", "A", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdListaSubclaAsig.DataSource = ds.Tables[0];
                    grdListaSubclaAsig.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA SUBCLASIFICACIÓN ESTADOS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA SUBCLASIFICACIÓN ESTADOS";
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

      
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA SUBCLASIFICACIÓN ESTADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA SUBCLASIFICACIÓN ESTADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ListaSubclaAsignados(string sCodigoCuenta, out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaSubclaCuentas(sCodigoCuenta,((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodSuc, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdSubclaAsignados.DataSource = ds.Tables[0];
                    grdSubclaAsignados.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA SUBCLASIFICACIÓN ASIGNADOS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA SUBCLASIFICACIÓN ASIGNADOS";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA SUBCLASIFICACIÓN ASIGNADOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA SUBCLASIFICACIÓN ASIGNADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("ActCreacionAsignacionSubclaAct.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sOUTCodigoSubcla, sMensajeError, sEtiqueta;

        try
        {
            if ((new clsActivosFijos((objGeneral)Session["servidor"])).GuardarEliminarSubclasificacion("GRABAR", lblCodigoSubcla.Text, txtDescripcionSubcla.Text, 
                                                                       ddlEstadoSubcla.Text, out sOUTCodigoSubcla, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    lblCodigoSubcla.Text = sOUTCodigoSubcla;
                    ListaSubclasificacion(out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

                    OKMessageBox1.ShowMessage("La información se guardo exitosamente");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR INFORMACION",sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR INFORMACION");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERRORF : GUARDAR INFORMACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR INFORMACION");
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR INFORMACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR INFORMACION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdListaSubclasificacion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensajeError, sEtiqueta;
        if (e.CommandName == "seleccionar")
        {
            string sOUTCodigoSubcla;

            try
            {
                for (int i = 0; i < grdListaSubclasificacion.Rows.Count; i++)
                    grdListaSubclasificacion.Rows[i].BackColor = System.Drawing.Color.White;


                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdListaSubclasificacion.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;


                lblCodigoSubcla.Text = ((Label)grdListaSubclasificacion.Rows[sNUMROW].FindControl("lblCodigoGRDLISTSUBCLA")).Text;
                txtDescripcionSubcla.Text = ((Label)grdListaSubclasificacion.Rows[sNUMROW].FindControl("lblDescripcionGRDLISTSUBCLA")).Text;
                ddlEstadoSubcla.SelectedValue = ((Label)grdListaSubclasificacion.Rows[sNUMROW].FindControl("lblEstadoGRDLISTSUBCLA")).Text;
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

            
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR REGISTRO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR REGISTRO");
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
            string sOUTCodigoSubcla;

            try
            {
                for (int i = 0; i < grdListaSubclasificacion.Rows.Count; i++)
                    grdListaSubclasificacion.Rows[i].BackColor = System.Drawing.Color.White;


                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdListaSubclasificacion.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;


                if ((new clsActivosFijos((objGeneral)Session["servidor"])).GuardarEliminarSubclasificacion("ELIMINAR", ((Label)grdListaSubclasificacion.Rows[sNUMROW].FindControl("lblCodigoGRDLISTSUBCLA")).Text, "",
                                                                       "", out sOUTCodigoSubcla, out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        ListaSubclasificacion(out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

                        lblCodigoSubcla.Text = "";
                        txtDescripcionSubcla.Text = "";
                        ddlEstadoSubcla.SelectedValue = "";

                        OKMessageBox1.ShowMessage("La información se elimino exitosamente");
                    }
                    else
                    {
                       
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR INFORMACIÓN", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR INFORMACIÓN");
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR INFORMACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR INFORMACIÓN");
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

             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR INFORMACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR INFORMACIÓN");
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

    protected void grdListaSubclaAsig_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdListaSubclaAsig.Rows.Count; i++)
                    grdListaSubclaAsig.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdListaSubclaAsig.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                lblCodigoSubclaAsig.Text = ((Label)grdListaSubclaAsig.Rows[sNUMROW].FindControl("lblCodigoGRDLISTSUBCLAASIG")).Text;
                lblDescripcionSubclaAsig.Text = ((Label)grdListaSubclaAsig.Rows[sNUMROW].FindControl("lblDescripcionGRDLISTSUBCLAASIG")).Text;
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR SUBCLASIFICACIÓN", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR SUBCLASIFICACIÓN");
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

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).CuentasContablesActivos(rblTipoBusqueda.SelectedValue, txtCodigoDescripcion.Text, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdCuentas.DataSource = ds.Tables[0];
                    grdCuentas.DataBind();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CUENTAS CONTABLES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CUENTAS CONTABLES");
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
             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: CUENTA CONTABLE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CUENTA CONTABLE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch
        {
            OKMessageBox1.ShowMessage("Cuenta No Existe");
        }
    }

    protected void grdCuentas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdCuentas.Rows.Count; i++)
                    grdCuentas.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdCuentas.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                lblNumCuentaPlan.Text = ((Label)grdCuentas.Rows[sNUMROW].FindControl("lblCueCodigoGRDCUE")).Text;
                lblNomCuentaPlan.Text = ((Label)grdCuentas.Rows[sNUMROW].FindControl("lblCueDescripcionGRDCUE")).Text;

                ListaSubclaAsignados(lblNumCuentaPlan.Text, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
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

              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: CUENTA CONTABLE", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CUENTA CONTABLE");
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

    protected void btnNuevoAsignacion_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        rblTipoBusqueda.SelectedValue = "COD";
        txtCodigoDescripcion.Text = "";

        ListaSubclasificacionEstados(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
        }

        grdCuentas.DataSource = null;
        grdCuentas.DataBind();

        grdSubclaAsignados.DataSource = null;
        grdSubclaAsignados.DataBind();


        lblNumCuentaPlan.Text = "";
        lblNomCuentaPlan.Text = "";

        lblCodigoSubclaAsig.Text = "";
        lblDescripcionSubclaAsig.Text = "";

        grdCuentas.Enabled = true;
        grdListaSubclaAsig.Enabled = true;

        txtOrdenPresentacion.Text = null;
    }

    protected void btnGuardarAsignacion_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        try
        {
            if (lblCodigoSubclaAsig.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar la subclasificación.");
                return;
            }

            if (lblNumCuentaPlan.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar una cuenta contable.");
                return;
            }

            /*if (txtOrdenPresentacion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la orden de presentación.");
                return;
            }*/
            
            if ((new clsActivosFijos((objGeneral)Session["servidor"])).GuardarEliminarSubclaCuentas("GRABAR", lblCodigoSubclaAsig.Text, lblNumCuentaPlan.Text,"-1",out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    ListaSubclaAsignados(lblNumCuentaPlan.Text, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

                    OKMessageBox1.ShowMessage("La información se guardo exitosamente");
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GUARDAR ASIGNACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ASIGNACIÓN");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GUARDAR ASIGNACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ASIGNACIÓN");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR ASIGNACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR ASIGNACION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdSubclaAsignados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdSubclaAsignados.Rows.Count; i++)
                    grdSubclaAsignados.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdSubclaAsignados.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                lblCodigoSubclaAsig.Text = ((Label)grdSubclaAsignados.Rows[sNUMROW].FindControl("lblCodigoGRDSUBCLAASIG")).Text;
                lblDescripcionSubclaAsig.Text = ((Label)grdSubclaAsignados.Rows[sNUMROW].FindControl("lblDescripcionSubclaGRDSUBCLAASIG")).Text;
                lblNumCuentaPlan.Text = ((Label)grdSubclaAsignados.Rows[sNUMROW].FindControl("lblCuentaGRDSUBCLAASIG")).Text;
                lblNomCuentaPlan.Text = ((Label)grdSubclaAsignados.Rows[sNUMROW].FindControl("lblDescripcionCuentaGRDSUBCLAASIG")).Text;
                txtOrdenPresentacion.Text = ((Label)grdSubclaAsignados.Rows[sNUMROW].FindControl("lblOrdenGRDSUBCLAASIG")).Text;

                grdCuentas.Enabled = false;
                grdListaSubclaAsig.Enabled = false;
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

            
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR");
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
                for (int i = 0; i < grdSubclaAsignados.Rows.Count; i++)
                    grdSubclaAsignados.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdSubclaAsignados.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                if ((new clsActivosFijos((objGeneral)Session["servidor"])).GuardarEliminarSubclaCuentas("ELIMINAR", ((Label)grdSubclaAsignados.Rows[sNUMROW].FindControl("lblCodigoGRDSUBCLAASIG")).Text,
                                                                                                       ((Label)grdSubclaAsignados.Rows[sNUMROW].FindControl("lblCuentaGRDSUBCLAASIG")).Text, "-1", out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("La información se elimino exitosamente");

                        ListaSubclaAsignados(((Label)grdSubclaAsignados.Rows[sNUMROW].FindControl("lblCuentaGRDSUBCLAASIG")).Text, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELMINAR ASIGNACION", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELMINAR ASIGNACION");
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
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELMINAR ASIGNACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELMINAR ASIGNACION");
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

             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR ASIGNACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR ASIGNACION");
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
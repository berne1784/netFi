using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosActivosFijos;
using System.Diagnostics;
using CapaDeValidacion;

public partial class ActivosFijos_IngresoSerialesBienes : System.Web.UI.Page
{
    string sError, PV_Error, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sCodigoOpcion = "ACTFIJO_INGRE_SERIAL_BIEN";
    string sSubCodigo = "INGRE_FOTO_ACT";
    const string CODIGO_OPCION = "ACTFIJO_INGRE_SERIAL_BIEN";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            rblActivo_SelectedIndexChanged(null, null);

            dsActivosFijos.dtComponentesDataTable dtDetalle = new dsActivosFijos.dtComponentesDataTable();
            ViewState.Add("detalleComp", dtDetalle);
            grdComponentes.DataSource = dtDetalle;
            grdComponentes.DataBind();

            lblNewDetalle.Text = "NEW";
            lblRowNumGRDBie.Text = "0";
            lblRowNumGRDBieOri.Text = "0";
            lblRowNumGRDBieDes.Text = "0";
        }
    }

    public void ListaComponetesBienes(string sGRD,string sCodigoBien, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaComponentes(sCodigoBien, ((objUsario)Session["usuarios"]).SCodigoUser, out PV_Error, out sError);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    if (sGRD == "B")
                    {
                        dsActivosFijos.dtComponentesDataTable dtDetalle = new dsActivosFijos.dtComponentesDataTable();
                        dtDetalle.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                        ViewState.Add("detalleComp", dtDetalle);
                        grdComponentes.DataSource = dtDetalle;
                        grdComponentes.DataBind();
                    }

                    if (sGRD == "O")
                    {
                        grdComponentesOrigen.DataSource = ds;
                        grdComponentesOrigen.DataBind();
                    }

                    if (sGRD == "D")
                    {
                        grdComponentesDestino.DataSource = ds;
                        grdComponentesDestino.DataBind();
                    }
                }
                else
                {
                    sEtiqueta = "MENAJE_BD : LISTA COMPONENTES";
                    sMensajeError = PV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA COMPONENTES";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: LISTA COMPONENTES", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: LISTA COMPONENTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void ListarSucursales(string OP,string sFiltro, string sGRD)
    {
        if (OP == "T")
        {
            try
            {
                DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).CargaListaBienes("", "", out sError, out PV_Error);
                if (sError.Length == 0)
                {
                    if (PV_Error.Length == 0)
                    {
                        if (sGRD == "B")
                        {
                            lblRowNumGRDBie.Text = "0";
                            
                            grdBienes.DataSource = ds.Tables[0];
                            grdBienes.DataBind();
                        }

                        if(sGRD =="O")
                        {
                            lblRowNumGRDBieOri.Text = "0";
                            
                            grdBienesOrigen.DataSource = ds.Tables[0];
                            grdBienesOrigen.DataBind();
                        }

                        if (sGRD == "D")
                        {
                            lblRowNumGRDBieDes.Text = "0";

                            grdBienesDestino.DataSource = ds.Tables[0];
                            grdBienesDestino.DataBind();
                        }

                        if (sGRD == "BC")
                        {
                            grdBienesControl.DataSource = ds.Tables[0];
                            grdBienesControl.DataBind();
                        }
                    }
                    else
                    {
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR BIENES(TODOS)", "" + PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR BIENES(TODOS)");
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR BIENES (TODOS)", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR BIENES (TODOS)");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR BIENES (TODOS)", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR BIENES (TODOS)");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (OP == "C")
        {
            try
            {
                DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).CargaListaBienes(sFiltro, "", out sError, out PV_Error);
                if (sError.Length == 0)
                {
                    if (PV_Error.Length == 0)
                    {
                        if (sGRD == "B")
                        {
                            lblRowNumGRDBie.Text = "0";

                            grdBienes.DataSource = ds.Tables[0];
                            grdBienes.DataBind();
                        }

                        if (sGRD == "O")
                        {
                            lblRowNumGRDBieOri.Text = "0";

                            grdBienesOrigen.DataSource = ds.Tables[0];
                            grdBienesOrigen.DataBind();
                        }

                        if (sGRD == "D")
                        {
                            lblRowNumGRDBieDes.Text = "0";

                            grdBienesDestino.DataSource = ds.Tables[0];
                            grdBienesDestino.DataBind();
                        }

                        if (sGRD == "BC")
                        {
                            grdBienesControl.DataSource = ds.Tables[0];
                            grdBienesControl.DataBind();
                        }
                    }
                    else
                    {
                       
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR BIENES(CODIGO)", "" + PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR BIENES(CODIGO)");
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR BIENES (CODIGO)", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR BIENES (CODIGO)");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR BIENES (CODIGO)", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR BIENES (CODIGO)");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (OP == "D")
        {
            try
            {
                DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).CargaListaBienes("", sFiltro, out sError, out PV_Error);
                if (sError.Length == 0)
                {
                    if (PV_Error.Length == 0)
                    {
                        if (sGRD == "B")
                        {
                            lblRowNumGRDBie.Text = "0";

                            grdBienes.DataSource = ds.Tables[0];
                            grdBienes.DataBind();
                        }

                        if (sGRD == "O")
                        {
                            lblRowNumGRDBieOri.Text = "0";

                            grdBienesOrigen.DataSource = ds.Tables[0];
                            grdBienesOrigen.DataBind();
                        }

                        if (sGRD == "D")
                        {
                            lblRowNumGRDBieDes.Text = "0";

                            grdBienesDestino.DataSource = ds.Tables[0];
                            grdBienesDestino.DataBind();
                        }

                        if (sGRD == "BC")
                        {
                            grdBienesControl.DataSource = ds.Tables[0];
                            grdBienesControl.DataBind();
                        }
                    }
                    else
                    {
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR BIENES(DESCRIPCION)", "" + PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR BIENES(DESCRIPCION)");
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR BIENES (DESCRIPCION)", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR BIENES (DESCRIPCION)");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR BIENES (DESCRIPCION)", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR BIENES (DESCRIPCION)");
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

    void ActualizarSerial()
    {
        try
        {
            for (int i = 0; i < grdBienes.Rows.Count; i++)
            {
                if (((TextBox)grdBienes.Rows[i].FindControl("txtSerialBienGRD")).Text.Length != 0)
                {
                    objGeneral objGen = (objGeneral)Session["servidor"];
                    string Mensaje, sPVError;
                    if ((new clsActivosFijos(objGen)).GuardarSerial(((Label)grdBienes.Rows[i].FindControl("lblCodigoBienGRD")).Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((TextBox)grdBienes.Rows[i].FindControl("txtSerialBienGRD")).Text, out Mensaje, out sPVError, out sError))
                    {
                        if (sPVError.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(Mensaje);
                        }
                        else
                        {
                            
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ACTUALIZAR SERIAL", "" + PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ACTUALIZAR SERIAL");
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
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ACTUALIZAR SERIAL", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ACTUALIZAR SERIAL");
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
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ACTUALIZAR SERIAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ACTUALIZAR SERIAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void ListaSoftwareLicencias(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaSoftwareLicencias(out PV_Error, out sError);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    ddlSoftwareLicencias.DataValueField = "BIE_CODIGO";
                    ddlSoftwareLicencias.DataTextField = "BIE_DESCRIPCION";

                    ddlSoftwareLicencias.DataSource = ds.Tables[0];
                    ddlSoftwareLicencias.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA SOFWARE LICENCIAS";
                    sMensajeError = PV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA SOFWARE LICENCIAS";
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

            

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA SOFWARE LICENCIAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA SOFWARE LICENCIAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }
    public void Guardar(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if ((new clsActivosFijos((objGeneral)Session["servidor"])).IngresoComponentesBienes(((objUsario)Session["usuarios"]).SCodigoUser,((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                        ((objUsario)Session["usuarios"]).SNombreMaquina, (DataTable)ViewState["detalleComp"], out PV_Error, out sError))
            {
                if (PV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR";
                    sMensajeError = PV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    protected void grdBienes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            string sMensajeError, sEtiqueta;
            try
            {
                grdBienes.Rows[int.Parse(lblRowNumGRDBie.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdBienes.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblRowNumGRDBie.Text = rowNum.ToString();

                string sCodigoBien = ((Label)grdBienes.Rows[rowNum].FindControl("lblCodigoBienGRD")).Text;
                lblCodigoBien.Text = ((Label)grdBienes.Rows[rowNum].FindControl("lblCodigoBienGRD")).Text;

                dsActivosFijos.dtComponentesDataTable dtDetalle = new dsActivosFijos.dtComponentesDataTable();
                ViewState.Add("detalleComp", dtDetalle);
                grdComponentes.DataSource = dtDetalle;
                grdComponentes.DataBind();

                ListaComponetesBienes("B",sCodigoBien, out sMensajeError, out sEtiqueta);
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

               

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR BIEN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR BIEN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }


            if (e.CommandName == "digitalizacion")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sCodigoBien = ((Label)grdBienes.Rows[rowNum].FindControl("lblCodigoBienGRD")).Text;
                if (sCodigoBien.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede cargar la digitalización por que no existe el codigo del bien...");
                    return;
                }

                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + "0" + "&NUMERO_OPERACION=" + sCodigoBien + "&ACTIVA=" + "A" + "&CODIGO_ALTERNO=" + "0";
                ModalPopupExtender_DOCUFIN.Show();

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

                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DIGITALIZACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DIGITALIZACIÓN");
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
        ListarSucursales(ddlFiltro.SelectedValue,txtFiltro.Text,"B");
    }

    protected void grdComponentes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "digitalizacion")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sCodigoBien = ((Label)grdComponentes.Rows[rowNum].FindControl("lblCodigoBienGRDCOMP")).Text;
                string sCodigoComponente = ((Label)grdComponentes.Rows[rowNum].FindControl("lblCodigoComponenteGRDCOMP")).Text;

                if (sCodigoBien.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede cargar la digitalización por que no existe el codigo del bien...");
                    return;
                }

                if (sCodigoComponente.Length == 0 || sCodigoComponente == "0")
                {
                    OKMessageBox1.ShowMessage("Para subir la digitalización tiene que guardar los componentes...");
                    return;
                }

                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + "0" + "&NUMERO_OPERACION=" + sCodigoBien + "&ACTIVA=" + "A" + "&CODIGO_ALTERNO=" + sCodigoComponente;
                ModalPopupExtender_DOCUFIN.Show();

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

                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DIGITALIZACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DIGITALIZACIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdComponentes.Rows.Count; i++)
                    grdComponentes.Rows[i].BackColor = System.Drawing.Color.White;


                lblNewDetalle.Text = "MODIFICA";

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdComponentes.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroGRID.Text = rowNum.ToString();

                lblCodigoBien.Text = ((Label)grdComponentes.Rows[rowNum].FindControl("lblCodigoBienGRDCOMP")).Text;
                txtDescripcion.Text = ((Label)grdComponentes.Rows[rowNum].FindControl("lblDescripcionGRDCOMP")).Text;
                txtValor.Text = ((Label)grdComponentes.Rows[rowNum].FindControl("lblValorGRDCOMP")).Text;
                lblCodigoComponente.Text = ((Label)grdComponentes.Rows[rowNum].FindControl("lblCodigoComponenteGRDCOMP")).Text;
                rblActivo.SelectedValue = ((Label)grdComponentes.Rows[rowNum].FindControl("lblEsActivoGRDCOMP")).Text;
                ddlSoftwareLicencias.SelectedValue = ((Label)grdComponentes.Rows[rowNum].FindControl("lblCodigoActivoGRDCOMP")).Text;
                ddlSoftwareLicencias_SelectedIndexChanged(null, null);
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR COMPONENTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR COMPONENTE");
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
                DataTable dtDetalle = (DataTable)ViewState["detalleComp"];
                dtDetalle.Rows.RemoveAt(rowNum);
                ViewState["detalle"] = dtDetalle;
                grdComponentes.DataSource = dtDetalle;
                grdComponentes.DataBind();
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR COMPONENTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR COMPONENTE");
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

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        Guardar(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            OKMessageBox1.ShowMessage("Los componentes se guardaron exitosamente...");
            ListaComponetesBienes("B",lblCodigoBien.Text, out sMensajeError, out sEtiqueta);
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

    protected void btnGuardarSeriales_Click(object sender, EventArgs e)
    {
        ActualizarSerial();
        ListarSucursales(ddlFiltro.SelectedValue, txtFiltro.Text, "B");
    }

    protected void ddlSoftwareLicencias_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoSoftLicen.Text = ddlSoftwareLicencias.SelectedValue;
    }

    protected void rblActivo_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (rblActivo.SelectedValue == "S")
        {
            ddlSoftwareLicencias.Enabled = true;
            ListaSoftwareLicencias(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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
            txtCodigoSoftLicen.Text = null;
            ddlSoftwareLicencias.Enabled = false;
            ddlSoftwareLicencias.DataSource = null;
            ddlSoftwareLicencias.DataBind();
        }
    }

    protected void btnBuscaOrigen_Click(object sender, EventArgs e)
    {
        ListarSucursales(ddlFiltroOrigen.SelectedValue, txtFiltroOrigen.Text, "O");
    }

    protected void btnBuscaDestino_Click(object sender, EventArgs e)
    {
        ListarSucursales(ddlFiltroDestino.SelectedValue, txtFiltroDestino.Text, "D");
    }

    protected void grdBienesOrigen_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            string sMensajeError, sEtiqueta;

            try
            {
                grdBienesOrigen.Rows[int.Parse(lblRowNumGRDBieOri.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdBienesOrigen.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblRowNumGRDBieOri.Text = rowNum.ToString();

                string sCodigoBien = ((Label)grdBienesOrigen.Rows[rowNum].FindControl("lblCodigoBienGRDORI")).Text;
                lblCodigoBienOrigen.Text = ((Label)grdBienesOrigen.Rows[rowNum].FindControl("lblCodigoBienGRDORI")).Text;

                ListaComponetesBienes("O", sCodigoBien, out sMensajeError, out sEtiqueta);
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ACTIVOS ORIGEN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ACTIVOS ORIGEN");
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

    protected void grdBienesDestino_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            string sMensajeError, sEtiqueta;

            try
            {
                grdBienesDestino.Rows[int.Parse(lblRowNumGRDBieDes.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdBienesDestino.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblRowNumGRDBieDes.Text = rowNum.ToString();

                string sCodigoBien = ((Label)grdBienesDestino.Rows[rowNum].FindControl("lblCodigoBienGRDDES")).Text;
                lblCodigoBienDestino.Text = ((Label)grdBienesDestino.Rows[rowNum].FindControl("lblCodigoBienGRDDES")).Text;

                ListaComponetesBienes("D", sCodigoBien, out sMensajeError, out sEtiqueta);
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ACTIVOS DESTINO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ACTIVOS DESTINO");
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

    protected void btnReasignar_Click(object sender, EventArgs e)
    {
        string sPV_Error = "", sMensajeError, sEtiqueta;

        try
        {
            if (lblCodigoBienOrigen.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que se seleccionar el Activo Origen...");
                return;
            }

            if (lblCodigoBienDestino.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que se seleccionar el Activo Destino...");
                return;
            }

            if (lblCodigoBienOrigen.Text == lblCodigoBienDestino.Text)
            {
                OKMessageBox1.ShowMessage("No se puede reasignar el componente al mismo Activo. Por favor seleccione otro activo Destino");
                return;
            }

            DataTable dt = new DataTable("componentes");

            dt.Columns.Add("pn_codigo_componente");

            for (int i = 0; i < grdComponentesOrigen.Rows.Count; i++)
            {
                if (((CheckBox)grdComponentesOrigen.Rows[i].FindControl("chkSelecciona")).Checked == true)
                {
                    DataRow dw = dt.NewRow();

                    dw["pn_codigo_componente"] = ((Label)grdComponentesOrigen.Rows[i].FindControl("lblCodigoComponenteGRDCOMPORI")).Text;

                    dt.Rows.Add(dw);
                }
            }

            if (dt.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun componente...");
                return;
            }

            if ((new clsActivosFijos((objGeneral)Session["servidor"])).ReasignacionComponentes(lblCodigoBienDestino.Text,lblCodigoBienOrigen.Text,
                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, 
                                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, 
                                                                        ((objUsario)Session["usuarios"]).SNombreMaquina,dt, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Componentes reasignados exitosamente...");

                    ListaComponetesBienes("O", lblCodigoBienOrigen.Text, out sMensajeError, out sEtiqueta);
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

                    ListaComponetesBienes("D", lblCodigoBienDestino.Text, out sMensajeError, out sEtiqueta);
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : REASIGNAR COMPONENTE",  sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : REASIGNAR COMPONENTE");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REASIGNAR COMPONENTE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : REASIGNAR COMPONENTE");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REASIGNAR COMPONENTE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REASIGNAR COMPONENTEE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdBinesControl_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "agregar")
        {
            int sNUMROW = int.Parse(e.CommandArgument.ToString());
            try
            {
                if (lblCodigoBien.Text.Length != 0)
                {
                    if (lblNewDetalle.Text == "NEW")
                    {
                        for (int i = 0; i < grdComponentes.Rows.Count; i++)
                        {
                            if (((Label)grdBienesControl.Rows[sNUMROW].FindControl("lblCodigoBienGRDBIECON")).Text == 
                                ((Label)grdComponentes.Rows[i].FindControl("lblCodigoActivoGRDCOMP")).Text)
                            {
                                OKMessageBox1.ShowMessage("El Bien: " + ((Label)grdBienesControl.Rows[sNUMROW].FindControl("lblCodigoBienGRDBIECON")).Text + " ya se ingreso anteriormente...");
                                return;
                            }
                        }

                        try
                        {
                            DataTable dtDetalle = (DataTable)ViewState["detalleComp"];

                            dtDetalle.Rows.Add(lblCodigoBien.Text,//--BIE_CODIGO
                                               ((Label)grdBienesControl.Rows[sNUMROW].FindControl("lblDescripcionBienGRDBIECON")).Text,//--DECRIPCION_COMPONENTE
                                               ((Label)grdBienesControl.Rows[sNUMROW].FindControl("lblValorBienGRDBIECON")).Text,//--VALOR_COMPONENTE
                                               "0",//--CODIGO_COMPONENTE
                                                ((Label)grdBienesControl.Rows[sNUMROW].FindControl("lblASBienGRDBIECON")).Text,  //--ES_ACTIVO O BIEN DE CONTROL
                                                ((Label)grdBienesControl.Rows[sNUMROW].FindControl("lblCodigoBienGRDBIECON")).Text,  //--CODIGO_ACTIVO
                                                ((Label)grdBienesControl.Rows[sNUMROW].FindControl("lblDescripcionBienGRDBIECON")).Text//--DESCRIPCION_ACTIVO
                                               );

                            ViewState["detalleComp"] = dtDetalle;
                            grdComponentes.DataSource = dtDetalle;
                            grdComponentes.DataBind();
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

                           
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR NUEVO DETALLE", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR NUEVO DETALLE");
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
                            DataTable dtdetalle = (DataTable)ViewState["detalleComp"];

                            dtdetalle.Rows[rowNum]["BIE_CODIGO"] = lblCodigoBien.Text;
                            dtdetalle.Rows[rowNum]["DECRIPCION_COMPONENTE"] = txtDescripcion.Text;
                            dtdetalle.Rows[rowNum]["VALOR_COMPONENTE"] = txtValor.Text;
                            dtdetalle.Rows[rowNum]["CODIGO_COMPONENTE"] = lblCodigoComponente.Text.Length == 0 ? "0" : lblCodigoComponente.Text;
                            dtdetalle.Rows[rowNum]["ES_ACTIVO"] = rblActivo.SelectedValue;
                            dtdetalle.Rows[rowNum]["CODIGO_ACTIVO"] = txtCodigoSoftLicen.Text;
                            dtdetalle.Rows[rowNum]["DESCRIPCION_ACTIVO"] = ddlSoftwareLicencias.SelectedItem;

                            ViewState["detalle"] = dtdetalle;
                            grdComponentes.DataSource = dtdetalle;
                            grdComponentes.DataBind();

                            lblNewDetalle.Text = "NEW";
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

                            
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ACTUALIZAR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ACTUALIZAR DETALLE");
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
                    OKMessageBox1.ShowMessage("Tiene que seleccionar el activo...");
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

              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR BIEN DE CONTROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR BIEN DE CONTROL");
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

    protected void brnBuscaBienControl_Click(object sender, EventArgs e)
    {
        ListarSucursales(ddlBuscaBienControl.SelectedValue, txtBuscaBienControl.Text, "BC");
    }
}
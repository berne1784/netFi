using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosContactCenter;
using CapaDatosObjetos;
using System.Data;
using System.Diagnostics;
using System.IO;
using ClosedXML.Excel;
using CapaDeValidacion;
using CapaDeDatos;
using AjaxControlToolkit;
using System.Data.SqlClient;

public partial class ContactCenter_PreguntasValidacion : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CCA_PV";
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    protected void Page_Load(object sender, EventArgs e)
    {

        

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;
            TabContainer1.ActiveTabIndex = 0;
            TabContainer1.Tabs[1].Enabled = false;
            btnGuardarRespuesta.Visible = false;

            //preguntaSINO(out sMensajeError, out sEtiqueta);
            //if (sMensajeError.Length != 0)
            //{
            //    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            //    if (sMensajeErrorAUDI.Length == 0)
            //    {
            //        OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
            //        return;
            //    }
            //    else
            //    {
            //        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
            //        return;
            //    }
            //}

        }
    }

    public void obtenerTipoPersona(out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = ""; sEtiqueta = "";
        try
        {
            DataSet ds = new clsPreguntasSeguridad((objGeneral)Session["servidor"]).obtenerPersona(txtidIdentificacion.Text, out sPV_Error, out sError);
            if (sError.Length == 0 || sPV_Error.Length == 0)
            {
                if(ds.Tables[0].Rows.Count != 0)
                {
                    lblCodigoSocio.Text = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
                    lblTipoPersona.Text = ds.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
                }
                else
                {
                    sEtiqueta = "SOCIO NO EXISTE";
                    sMensajeError = "No existe socio con el número de identificación ingresada.";
                    log.Error("Socio no existe dentro de la base");
                }
            }
            else
            {
                sEtiqueta = "ERROR INFORMACION SOCIO";
                sMensajeError = "Ocurrió un error al momento de obtener información del socio, informe a sistemas.";
                log.Error("Error al obtener informacion de socio " + sError + " " + sPV_Error);
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "ERROR INFORMACION SOCIO";
            sMensajeError = "Ocurrió un error al momento de obtener información del socio, informe a sistemas.";
            log.Error("Error al obtener informacion de socio " + ex.Message);
        }
    }


    public void listarPreguntas(out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = ""; sEtiqueta = "";
        string existe="0", sMensaje; 
        try
        {
            new clsPreguntasSeguridad((objGeneral)Session["servidor"]).obtenerMensaje(lblCodigoSocio.Text, out sMensaje, out sPV_Error, out sError);
            if (sError.Length != 0 || sPV_Error.Length != 0)
            {

                sEtiqueta = "ERROR";
                sMensajeError = "Ocurrió un error interno, informe a sistemas.";
                log.Error("Ocurrio un error al obtener mensaje para verificar si el usuario esta restringido ");
                
            }
            if(sMensaje.Length == 0)
            {            
                //DataSet dsR = new clsInformacion((objGeneral)Session["servidor"]).CargarDatosSql("SELECT COUNT(*) FROM COOPCREA.CONTACTCENTER_USUARIO_RESTRINGIDO WHERE CODIGO_SOCIO = " + lblCodigoSocio.Text + " and trunc(FECHA_RESTRINGIDO) = trunc(SYSDATE)", out sError);

                //if (dsR.Tables[0].Rows.Count != 0 || dsR == null)
                //    existe = dsR.Tables[0].Rows[0][0].ToString().Trim();

                // if(existe.Equals("0"))
                // { 
                DataSet ds = new clsPreguntasSeguridad((objGeneral)Session["servidor"]).ListaPreguntasSeguridad(lblTipoPersona.Text, out sPV_Error, out sError);
                if (sError.Length == 0 || sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        mostrarPreguntas(ds);
                        btnGuardarRespuesta.Visible=true;
                    }
                    else
                    {
                        sEtiqueta = "ERROR INFORMACION SOCIO";
                        sMensajeError = "Ocurrió un error al obtener preguntas de seguridad, informe a sistemas.";
                        log.Error("Error al obtener preguntas de seguridad: " + sError + " " + sPV_Error);
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : LISTA PREGUNTAS DE SEGURIDAD";
                    sMensajeError = "Ocurrió un error al obtener preguntas de seguridad, informe a sistemas.";
                    log.Error("Error al obtener preguntas de seguridad: " + sError + " " + sPV_Error);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("El usuario fue restringido por no contestar correctamente las preguntas de seguridad." + "<br>" + "  Por favor indicar que se acerque a la oficina más cercana.", "USUARIO RESTRINGIDO");
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "ERROR : LISTA PREGUNTAS DE SEGURIDAD";
            sMensajeError = "Ocurrió un error al obtener preguntas de seguridad, informe a sistemas.";

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();


            log.Error("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ContactCenterPreguntas");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void historial3meses(out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = ""; sEtiqueta = "";
        try
        {
            DataSet ds = new clsPreguntasSeguridad((objGeneral)Session["servidor"]).historialRespuestas(lblCodigoSocio.Text, out sPV_Error, out sError);
            if (sError.Length == 0 || sPV_Error.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    mostrarRespuestas(ds);
                }
            }
            else
            {
                sEtiqueta = "ERROR LISTAR HISTORIAL";
                sMensajeError = "Ocurrió un error al listar el historial de respuestas, informe a sistemas.";
                log.Error("Error al obtener preguntas de seguridad: " + sError + " " + sPV_Error);
            }
        }
        catch(Exception ex)
        {
            sEtiqueta = "ERROR LISTAR HISTORIAL";
            sMensajeError = "Ocurrió un error al listar el historial de respuestas, informe a sistemas.";

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();


            log.Error("Ha ocurrido un error al momento de realizar la consulta del historial de respuestas. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ContactCenterPreguntas");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR HISTORIAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void preguntaSINO(out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = ""; sEtiqueta = "";
        try
        {
            DataSet ds = new clsPreguntasSeguridad((objGeneral)Session["servidor"]).obtenerPreguntaSINO(out sPV_Error, out sError);
            if (sError.Length == 0 || sPV_Error.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    mostrarPreguntasSINO(ds);
                }
                else
                {
                    sEtiqueta = "ERROR OBTENER PREGUNTAS SI/NO";
                    sMensajeError = "Ocurrió un error al obtener preguntas de seguridad, informe a sistemas.";
                    log.Error("Error al obtener preguntas de seguridad: " + sError + " " + sPV_Error);
                }
            }
            else
            {
                sEtiqueta = "ERROR OBTENER PREGUNTAS SI/NO";
                sMensajeError = "Ocurrió un error al obtener preguntas de seguridad, informe a sistemas.";
                log.Error("Error al obtener preguntas de seguridad: " + sError + " " + sPV_Error);
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "ERROR OBTENER PREGUNTAS SI/NO";
            sMensajeError = "Ocurrió un error al obtener preguntas de seguridad, informe a sistemas.";

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();


            log.Error("Ha ocurrido un error al momento de obtener preguntas de seguridad SINO. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ContactCenterPreguntas");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : OBTENER PREGUNTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : OBTENER PREGUNTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void mostrarPreguntas(DataSet ds)
    {
        try
        { 
            DataTable dataSDTDATOS = new DataTable();

            dataSDTDATOS.Columns.Add(new DataColumn("ID_PREGUNTA", typeof(string)));
            dataSDTDATOS.Columns.Add(new DataColumn("OBLIGATORIA", typeof(string)));
            dataSDTDATOS.Columns.Add(new DataColumn("PREGUNTA", typeof(string)));
            dataSDTDATOS.Columns.Add(new DataColumn("RESPUESTA", typeof(string)));

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                DataRow dwi = dataSDTDATOS.NewRow();

                dwi["PREGUNTA"] = ds.Tables[0].Rows[i]["PREGUNTA"].ToString();
                dwi["ID_PREGUNTA"] = ds.Tables[0].Rows[i]["ID_PREGUNTA"].ToString();
                dwi["OBLIGATORIA"] = ds.Tables[0].Rows[i]["OBLIGATORIA"].ToString();

                string sql = remplazarCodigoSocio(ds.Tables[0].Rows[i]["SQL"].ToString());

                if (sql.Length > 0)
                {
                    DataSet dsR = new clsInformacion((objGeneral)Session["servidor"]).CargarDatosSql(sql, out sError);
                    if (sError.Length == 0)
                    {
                        if (dsR.Tables[0].Rows.Count == 0)
                            dwi["RESPUESTA"] = "No encontrado";
                        else
                            dwi["RESPUESTA"] = dsR.Tables[0].Rows[0][0].ToString().Trim();

                        dataSDTDATOS.Rows.Add(dwi);
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR CONSULTA");
                        return;
                    }
                }

            }

            grdPreguntasSocio.DataSource = dataSDTDATOS;
            grdPreguntasSocio.DataBind();
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();


            log.Error("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ContactCenterPreguntas");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void mostrarRespuestas(DataSet ds)
    {
        try
        {
            DataTable dataSDTDATOS = new DataTable();

            dataSDTDATOS.Columns.Add(new DataColumn("PREGUNTA", typeof(string)));
            dataSDTDATOS.Columns.Add(new DataColumn("RESPUESTA", typeof(string)));
            dataSDTDATOS.Columns.Add(new DataColumn("FECHA_RESPUESTA", typeof(string)));
            dataSDTDATOS.Columns.Add(new DataColumn("USUARIO_SISTEMA", typeof(string)));
            dataSDTDATOS.Columns.Add(new DataColumn("CODIGO_USUARIO", typeof(string)));

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                DataRow dwi = dataSDTDATOS.NewRow();

                dwi["PREGUNTA"] = ds.Tables[0].Rows[i]["PREGUNTA"].ToString();
                dwi["RESPUESTA"] = ds.Tables[0].Rows[i]["RESPUESTA"].ToString();
                dwi["FECHA_RESPUESTA"] = ds.Tables[0].Rows[i]["FECHA_RESPUESTA"].ToString();
                dwi["USUARIO_SISTEMA"] = ds.Tables[0].Rows[i]["USUARIO_SISTEMA"].ToString();
                dwi["CODIGO_USUARIO"] = ds.Tables[0].Rows[i]["CODIGO_USUARIO"].ToString();

                dataSDTDATOS.Rows.Add(dwi);
            }

            grdSDTHISTORIAL.DataSource = dataSDTDATOS;
            grdSDTHISTORIAL.DataBind();
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();


            log.Error("Ha ocurrido un error al momento de consultar historial. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ContactCenterPreguntas");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void mostrarPreguntasSINO(DataSet ds)
    {
        try
        {
            DataTable dataSDTDATOS = new DataTable();

            dataSDTDATOS.Columns.Add(new DataColumn("ID_PREGUNTASINO", typeof(string)));
            dataSDTDATOS.Columns.Add(new DataColumn("TIPO_SCRIPT", typeof(string)));
            dataSDTDATOS.Columns.Add(new DataColumn("PREGUNTA", typeof(string)));
            dataSDTDATOS.Columns.Add(new DataColumn("RESPUESTA", typeof(string)));
            dataSDTDATOS.Columns.Add(new DataColumn("SQL", typeof(string)));

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                DataRow dwi = dataSDTDATOS.NewRow();

                dwi["PREGUNTA"] = ds.Tables[0].Rows[i]["PREGUNTA"].ToString();
                dwi["ID_PREGUNTASINO"] = ds.Tables[0].Rows[i]["ID_PREGUNTASINO"].ToString();
                dwi["TIPO_SCRIPT"] = ds.Tables[0].Rows[i]["TIPO_SCRIPT"].ToString();
                dwi["SQL"] = ds.Tables[0].Rows[i]["SQL"].ToString();


                if (ds.Tables[0].Rows[i]["TIPO_SCRIPT"].ToString().Equals("1"))
                {
                    string sql = remplazarCodigoSocio(ds.Tables[0].Rows[i]["SQL"].ToString());

                    if (sql.Length > 0)
                    {
                        DataSet dsR = new clsInformacion((objGeneral)Session["servidor"]).CargarDatosSql(sql, out sError);

                        if (dsR.Tables[0].Rows.Count == 0)
                            dwi["RESPUESTA"] = "No encontrado";
                        else
                            dwi["RESPUESTA"] = dsR.Tables[0].Rows[0][0].ToString().Trim();                       
                    }
                }
                else
                {
                    string respuesta = new clsPreguntasSeguridad((objGeneral)Session["servidor"]).obtenerRespuestaSINO(ds.Tables[0].Rows[i]["SQL"].ToString(),
                                        ds.Tables[0].Rows[i]["ID_PREGUNTASINO"].ToString(), lblCodigoSocio.Text, out sPV_Error, out sError);
                    dwi["RESPUESTA"] = respuesta;
                }


                //string sql = remplazarCodigoSocio(ds.Tables[0].Rows[i]["SQL"].ToString());

              

                dataSDTDATOS.Rows.Add(dwi);                 

            }

            grdPREGUNTASINO.DataSource = dataSDTDATOS;
            grdPREGUNTASINO.DataBind();
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();


            log.Error("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ContactCenterPreguntas");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public string remplazarCodigoSocio(string consulta)
    {

        log.Info(consulta);
        string sql = "SELECT replace('" + consulta + "', '&CODIGO_SOCIO&', to_char('" + lblCodigoSocio.Text + "')) FROM dual";

        log.Info("Respuesta " + sql);
        DataSet dsR = new clsInformacion((objGeneral)Session["servidor"]).CargarDatosSql(sql, out sError);

        if (dsR.Tables[0].Rows.Count != 0)
            return dsR.Tables[0].Rows[0][0].ToString().Trim();
        else
            return null;
    }   

    protected void btnGuardarRespuestas_Click(object sender, EventArgs e)
    {
        int count = 0;
        int countCorreto = 0;
        int correcto = 1;
        int incorrecto = 1;

        string sPVError, sMensajeError, sEtiqueta, sRespuestasInfo;

        for (int j = 0; j < grdPreguntasSocio.Rows.Count; j++)
        {
            if (((CheckBox)grdPreguntasSocio.Rows[j].FindControl("chkSeleccionaRC")).Checked == false && ((CheckBox)grdPreguntasSocio.Rows[j].FindControl("chkSeleccionaRI")).Checked == false)
            {
                OKMessageBox1.ShowMessage("Todos los campos son obligatorios","Campos incompletos");
                return;
            }
        }

        for (int i = 0; i < grdPreguntasSocio.Rows.Count; i++)
        {

            if (((Label)grdPreguntasSocio.Rows[i].FindControl("lblidPreguntaObli")).Text == "0")            
                count++;           

            if (((CheckBox)grdPreguntasSocio.Rows[i].FindControl("chkSeleccionaRC")).Checked == true)
            {                
                correcto = 0;               

                if (((Label)grdPreguntasSocio.Rows[i].FindControl("lblidPreguntaObli")).Text == "0")                
                    countCorreto++;               
            }
            else            
                correcto = 1;
                         

            if (((CheckBox)grdPreguntasSocio.Rows[i].FindControl("chkSeleccionaRI")).Checked == true)                      
                incorrecto = 0;            
            else                       
                incorrecto = 1;
                      

            string respuestaBD = ((Label)grdPreguntasSocio.Rows[i].FindControl("lblRespuestagrdPreguntasSocio")).Text;
            string idPregunta = ((Label)grdPreguntasSocio.Rows[i].FindControl("lblidPreguntasSocio")).Text; 


            if ( (new clsPreguntasSeguridad((objGeneral)Session["servidor"]).guardarRespuestasSeguridad(respuestaBD, respuestaBD, lblCodigoSocio.Text, idPregunta, correcto, incorrecto, ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError)) )
            {
                if (sPVError.Length != 0)
                {
                    log.Error("Ha ocurrido un error al momento de rguardar la consulta. Proyecto: ContactCenterPreguntas " + sPVError + " " + sError);
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA DATOS", "" , out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA DATOS");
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

        if (countCorreto == count)
        {
            sRespuestasInfo = "C";
            OKMessageBox1.ShowMessage("Usuario validado exitosamente, puede continuar.", "USUARIO VALIDADO");
            
            preguntaSINO(out sMensajeError, out sEtiqueta);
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
            TabContainer1.ActiveTabIndex = 1;
            TabContainer1.Tabs[0].Enabled = false;
            TabContainer1.Tabs[1].Enabled = true;
        }
        else
        {
            sRespuestasInfo = "I";
            TabContainer1.Tabs[1].Enabled = false;
            OKMessageBox1.ShowMessage("Usuario no fue validado, no puede continuar", "USUARIO NO VALIDADO");


        }

        if ((new clsPreguntasSeguridad((objGeneral)Session["servidor"]).guardarHistorial(lblCodigoSocio.Text, "P", sRespuestasInfo,
                                                                            ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError)))
        {
            if (sPVError.Length != 0)
            {
                log.Error("Ha ocurrido un error al momento de guardar historial. Proyecto: ContactCenterPreguntas " + sPVError + " " + sError);
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR HISTORIAL", "", out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA DATOS");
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

    public void restringuirUsuario()
    {
        string sPVError;

        if ((new clsPreguntasSeguridad((objGeneral)Session["servidor"]).guardarUsuarioRestringido(lblCodigoSocio.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError)))
        {
            if (sPVError.Length != 0)
            {
                log.Error("Ha ocurrido un error al momento de rguardar la consulta. Proyecto: ContactCenterPreguntas " + sPVError + " " + sError);
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA DATOS", "", out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA DATOS");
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

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if(txtidIdentificacion.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Ingresar número de identificación", "Ingresar Número");
            return;
        }

        obtenerTipoPersona(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
        }

        listarPreguntas(out sMensajeError, out sEtiqueta); //obtener rubros
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        historial3meses(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

      
        
    }

    protected void btnGuardarRespuestasSINO_Click(object sender, EventArgs e)
    {
        string resp = "", sPVError, sRespuestasInfo = "";
        int correcto = 0;

        for (int i = 0; i < grdPREGUNTASINO.Rows.Count; i++)
        {            

            if (((RadioButton)grdPREGUNTASINO.Rows[i].FindControl("chkSeleccionaSI")).Checked == true)
                resp = "SI";
            else
                resp = "NO";


            if (((Label)grdPREGUNTASINO.Rows[i].FindControl("lblidRespuestaSQL")).Text.Equals(resp))
                correcto++;


            if ((new clsPreguntasSeguridad((objGeneral)Session["servidor"]).guardarRespuestasSINO(((Label)grdPREGUNTASINO.Rows[i].FindControl("lblidPreguntasID")).Text, 
                                                                            lblCodigoSocio.Text, resp, ((Label)grdPREGUNTASINO.Rows[i].FindControl("lblidRespuestaSQL")).Text, 
                                                                            ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError)))
            {
                if (sPVError.Length != 0)
                {
                    log.Error("Ha ocurrido un error al momento de rguardar la consulta. Proyecto: ContactCenterPreguntas " + sPVError + " " + sError);
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DATOS", "", out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA DATOS");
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
        if (correcto == 5)
        {
            sRespuestasInfo = "C";
            OKMessageBox1.ShowMessage("Usuario validado exitosamente, puede continuar", "USUARIO VALIDADO");
          //  return;
        }
        else
        {
            sRespuestasInfo = "I";
            OKMessageBox1.ShowMessage("Usuario no contesto las preguntas correctamente, NO PUEDE CONTINUAR", "USUARIO NO PERMITIDO");
          //  return;
        }

        btnRespuestasSINO.Enabled = false;

        if ((new clsPreguntasSeguridad((objGeneral)Session["servidor"]).guardarHistorial(lblCodigoSocio.Text, "S", sRespuestasInfo,
                                                                            ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError)))
        {
            if (sPVError.Length != 0)
            {
                log.Error("Ha ocurrido un error al momento de guardar historial. Proyecto: ContactCenterPreguntas " + sPVError + " " + sError);
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR HISTORIAL", "", out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA DATOS");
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
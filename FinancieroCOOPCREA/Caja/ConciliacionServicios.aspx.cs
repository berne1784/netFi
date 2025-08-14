using Aspose.Zip;
using Aspose.Zip.Saving;
using CapaDatosExtremeMediator;
using CapaDatosExtremeMediator.Modelos.Generales;
using CapaDatosObjetos;
using CapaDatosPagoServicios;
using CapaDeValidacion;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;

public partial class Caja_ConciliacionServicios : System.Web.UI.Page
{
    string sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI, sCodigoErrorAUDI;
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    r2d2 r = new r2d2();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;
            if (((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "ASIS_OPE" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "SUP_OPERA" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "DIR_OP" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "PRG_TICS" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "ANA_OPE" &&
                 ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "AUX_TESOR")
            {
                OKMessageBox2.ShowMessage("Estimado usuario no tiene permisos para esta opción." + ((objUsario)Session["usuarios"]).SCodigoRol);
                return;
            }

            DataTable respuesta = institucionesConciliacion(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            else
            {
                ddlInstituciones.DataSource = respuesta;
                ddlInstituciones.DataTextField = "Descripcion";
                ddlInstituciones.DataBind();
            }
        }
    }
    private DataTable institucionesConciliacion(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPVError, sError;

        DataTable dtcuentas = new DataTable();

        dtcuentas.Columns.Add("Id");
        dtcuentas.Columns.Add("Descripcion");

        try
        {
            DataSet ds = (new clsConciliacionesServicios((objGeneral)Session["servidor"])).EntidadesConciliacion(out sPVError, out sError);
            if (sError.Length == 0 && sPVError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    Session["respuestaEntidades"] = ds;
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        DataRow row = dtcuentas.NewRow();
                        row["Id"] = ds.Tables[0].Rows[i]["ID_ENTIDAD"].ToString();
                        row["Descripcion"] = ds.Tables[0].Rows[i]["NOMBRE_ENTIDAD"].ToString();
                        dtcuentas.Rows.Add(row);
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No existe entidades parametrizadas";
                }
                return dtcuentas;
            }
            else
            {
                sEtiqueta = "MENSAJE BD : CREDENCIALES";
                sMensajeError = sPVError;
                return null;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ConciliacionServicios.");

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
            return null;
        }
    }
    private void DatosProductos(string sCodigoId, out string sError)
    {
        string sPVError;
        sError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsConsultaPagoServicios(objGen)).CodigosMediator(sCodigoId, out sPVError, out sError);
            if (sError.Length == 0)
            {
                lblCodConciliacion.Text = dt.Tables[0].Rows[0]["CODIGO_CONCILIACION"].ToString();
                lblTipCodConciliacion.Text = dt.Tables[0].Rows[0]["TIPO_SERVICIO_CONCILIACION"].ToString();
            }
            else
            {
                log.Error("Ha ocurrido un error al momento de seleccionar el tipo de busqueda. Mensaje de Error: " + sError + " Proyecto: Etapa.");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], sCodigoId, this.GetType().Name, "0", "0", "ERROR : CARGAR TIPOS SERVICIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR TIPOS SERVICIOS");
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
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de seleccionar el tipo de busqueda. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa.");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], sCodigoId, this.GetType().Name, "0", "0", "Exception : CARGAR TIPOS SERVICIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR TIPOS SERVICIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void verificarDias(string sFechaConciliacion, out string verificarDia, out string sMensajeError)
    {
        sMensajeError = "";
        verificarDia = "";

        string sPVError, sError;
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            new clsConciliacionesServicios(objGen).verificarDia(sFechaConciliacion, out verificarDia, out sPVError, out sError);

            if (sError.Length != 0)
            {
                if (sPVError.Length != 0)
                    sMensajeError = sPVError;
            }
            else
                sMensajeError = sError;
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error" + ex);
        }
    }

    public void obtenerTransaTranvia(string sFechaConciliacion, out string sMensajeError, out string rutaCreada)
    {
        sMensajeError = ""; rutaCreada = "";

        System.Data.DataTable DataSetCabecera = null;
        System.Data.DataTable DataSetDetalle = null;

        string sMensajeErrorConciliacion="";

        string sPVError, sError;
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsConciliacionesServicios(objGen)).LisTransaccionesTranvia(txtFechaInicial.Text, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        DataSetCabecera = ds.Tables[0];
                        DataSetDetalle = ds.Tables[1];

                        new clsGeneradorReportes().conciliacionTranvia(txtFechaInicial.Text, DataSetCabecera, DataSetDetalle, out sMensajeErrorConciliacion, out rutaCreada);
                        if (sMensajeErrorConciliacion != "")
                        {
                            sMensajeError = sMensajeErrorConciliacion;
                            return;
                        }
                    }
                    else
                        sMensajeError = "No existe configurado la información para el pago. Informar a Sistemas";
                }
                else
                    sMensajeError = sError;
            }
            else
                sMensajeError = sPVError;
        }
        catch (Exception ex)
        {
            sMensajeError = "Error" + ex;
        }
    }   

    protected void btnGenerar_Click(object sender, EventArgs e)
    {
        string sMsgError = "", sMappedRespCode = "", sRetCode = "", sPVError, sError, sEntidadId = "", secuenciasList = "", maquinaIP = "";
        string path = @"c:\ArchivosConciliacion\";

        SecuenciaPagos secuenciaPagos = new SecuenciaPagos();
        List<secuencias> secuenciaPagosList = new List<secuencias>();
        List<secuencias> RespuestaDatos = null;
        List<secuencias> resultadosConsolidados = new List<secuencias>();
        try
        {
            Directory.CreateDirectory(path);
            StreamWriter objWrite = null;

            DataSet respuesta = (DataSet)Session["respuestaEntidades"];
            for (int i = 0; i < respuesta.Tables[0].Rows.Count; i++)
            {
                if (respuesta.Tables[0].Rows[i]["NOMBRE_ENTIDAD"].ToString() == ddlInstituciones.SelectedValue)
                    sEntidadId = respuesta.Tables[0].Rows[i]["ID_ENTIDAD"].ToString();
            }

            objGeneral objGen = (objGeneral)Session["servidor"];

            /******  Generacion del Reporte para PAGO DIRECTO ******/
            if (sEntidadId == "103") 
            {
                var listFiles = new List<string>();
                var listProcedures = new List<string>();
                listProcedures.Add("P_COMPENSACION_BR");
                listProcedures.Add("P_COMPENSACION_BR_RESUMEN");
                listProcedures.Add("P_COMPENSACION_BR_TRAMAS");
                listProcedures.Add("P_REPORTE_NOTIFICACIONES");
                foreach (var procedure in listProcedures)
                {
                    DataSet datosBR = ((new clsConciliacionesServicios(objGen)).DatosCompensacionBR(procedure, sEntidadId, txtFechaInicial.Text, out sPVError, out sError));
                    if (String.IsNullOrEmpty(sError))
                    {
                        if (String.IsNullOrEmpty(sPVError))
                        {
                            var rep = generarArchivoBanred(procedure + "_", datosBR);
                            if (rep != "") listFiles.Add(rep);
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sPVError, "DT ERROR");
                            log.Error("DT Ha ocurrido un error al generar reporte de conciliacion BANRED: " + procedure + ": " + sPVError);
                            return;
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, "DB ERROR");
                        log.Error("DB Ha ocurrido un error al generar reporte de conciliacion BANRED: " + procedure + ": " + sError);
                        return;
                    }
                }
                if (listFiles.Count > 0)
                {
                    var nomZip = "Banred_" + txtFechaInicial.Text.Replace('/', '_').Replace('\\', '_');
                    var tmp = generarZip(nomZip, listFiles);
                    Response.Redirect("~/printxls.aspx?archivo=" + tmp);
                }
                else {
                    OKMessageBox1.ShowMessage("No se ha encontrado archivos generados", "ERROR ZIP");
                }                
                return;
            }
            
            if(sEntidadId == "104")
            {
               // string sFechaConciliacion = DateTime.Now.ToString("dd/MM/yyyy");
                string verificarDia = "";
                string rutaCreada = "";
                string sMensajeError = "";

                verificarDias(txtFechaInicial.Text, out verificarDia, out sMensajeError);
                if (verificarDia == "0")
                {
                    obtenerTransaTranvia(txtFechaInicial.Text, out sMensajeError, out rutaCreada);
                    if (sMensajeError != "")
                    {
                        OKMessageBox1.ShowMessage("No se pude generar el archivo de conciiación:" + sMensajeError, "ERROR");
                        log.Error("Ha ocurrido un error al generar archivo tranvia. Mensaje de Error: " + sMensajeError + " Proyecto: ConciliacionTranvia.");
                        return;
                    }
                    Response.Redirect("~/printxls.aspx?archivo=" + rutaCreada);
                }
                else
                    OKMessageBox1.ShowMessage("No se puede generar archivo de conciliación de fines de semana o feriados"
                                            + "<br>" + "SELECCIONE EL SIGUIENTE DIA HÁBIL", "INFORMACIÓN");
                return;
            }            
            
            /*  Continua el flujo normal */

            DatosProductos(sEntidadId, out sError);
            if(sError.Length != 0)
            {
                OKMessageBox1.ShowMessage("Error al obtener productos " + "<br>" +
                              "Mensaje: " + sError + "<br>" +
                              "INFORMAR AL SISTEMA ", "ERROR");
                return;
            }
            
            DataSet ds = ((new clsConciliacionesServicios(objGen)).DatosSecuenciasConciliacion(sEntidadId, txtFechaInicial.Text, out sPVError, out sError));
            if (String.IsNullOrEmpty(sPVError))
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (sEntidadId == "108")
                    {
                        DataSet datosconci = ((new clsConciliacionesServicios(objGen)).DatosConciliacion(sEntidadId, out sPVError, out sError));
                        generarArchivoFarmasol(datosconci);
                        return;
                    }

                    if (sEntidadId == "109")//GadGualaceo
                    {
                        DataSet datosconci = ((new clsConciliacionesServicios(objGen)).DatosConciliacion(sEntidadId, out sPVError, out sError));
                        generarArchivoGadGualaceo(datosconci);
                        return;
                    }

                    if (sEntidadId == "111")//PrefecturaAzuay
                    {
                        DataSet datosconci = ((new clsConciliacionesServicios(objGen)).DatosConciliacion(sEntidadId, out sPVError, out sError));
                        generarArchivoPrefecturaAzuay(datosconci);
                        return;
                    }
                    
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        secuenciaPagosList.Add(new secuencias()
                        {
                            secCREA = ds.Tables[0].Rows[i]["SECUENCIA_PAGO"].ToString()
                        });

                    }

                    // Fragmentar en bloques de 50
                    int chunkSize = 50;
                    int totalItems = secuenciaPagosList.Count;
                    int totalChunks = (int)Math.Ceiling((double)totalItems / chunkSize);

                    for (int i = 0; i < totalChunks; i++)
                    {
                        List<secuencias> chunk = secuenciaPagosList
                            .Skip(i * chunkSize)
                            .Take(chunkSize)
                            .ToList();

                        SecuenciaPagos secuenciaPagosChunk = new SecuenciaPagos()
                        {
                            secuencias = chunk
                        };

                        secuenciasList = encriptarJson(secuenciaPagosChunk);

                        // Hacer la llamada y obtener la respuesta parcial
                        List<secuencias> resultadoParcial = (new clsConsultas(objGen))
                            .consultaEntidades<List<secuencias>>(
                                maquinaIP,
                                lblCodConciliacion.Text,
                                lblTipCodConciliacion.Text,
                                "",
                                secuenciasList,
                                "",
                                ((objUsario)Session["usuarios"]).SCodigoUser,
                                out sMsgError,
                                out sMappedRespCode,
                                out sRetCode
                            );

                        // Agregar a la lista final si hubo respuesta
                        if (resultadoParcial != null)
                        {
                            resultadosConsolidados.AddRange(resultadoParcial);
                        }
                    }

                    





                    /*secuenciaPagos.secuencias = secuenciaPagosList;
                    secuenciasList = encriptarJson(secuenciaPagos);

                    maquinaIP = ConfigurationManager.AppSettings["canalVentanilla"];

                    RespuestaDatos = (new clsConsultas((objGeneral)Session["servidor"])).consultaEntidades<List<secuencias>>(maquinaIP, lblCodConciliacion.Text,
                                                                    lblTipCodConciliacion.Text, "", secuenciasList, "", ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                    out sMsgError, out sMappedRespCode, out sRetCode);*/

                    if (sMsgError.Equals("ALL: TRANSACCION CORRECTA"))
                    {                       
                        DataSet datosconci = ((new clsConciliacionesServicios(objGen)).DatosConciliacion(sEntidadId, out sPVError, out sError));

                        if (String.IsNullOrEmpty(sPVError))
                        {
                            if (sEntidadId == "101")                            
                                generarArchivoEtapa(datosconci, resultadosConsolidados);                            
                            if (sEntidadId == "102")                            
                                generarArchivoCisnergia(datosconci, resultadosConsolidados);                                                       
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sPVError, "ERROR");
                            log.Error("Ha ocurrido un error: " + sPVError + " Proyecto: ConciliacionServicios.");
                        }
                    }
                    else
                    {
                        log.Error("Ha ocurrido un error al momento de obtener secuencias. Mensaje de Error: " + sMsgError + " Proyecto: ConciliacionServicios");
                        OKMessageBox1.ShowMessage("Error al obtener secuencias " + "<br>" +
                                "Mensaje: " + sMsgError + "<br>" +
                                "INFORMAR AL SISTEMA ", "ERROR");
                    }
                    
                }
                else
                {
                    log.Error("Cursor vacios para obtener pagos. Proyecto: ConciliacionServicios");
                    OKMessageBox1.ShowMessage("No existe pagos con dicha fecha ", "INFORMACIÓN");
                }
            }
            else
            {
                log.Error("Ha ocurrido un error al momento de obtener secuencias. Mensaje de Error: " + sPVError + " Proyecto: ConciliacionServicios");
                OKMessageBox1.ShowMessage("Error al obtener secuencias " + "<br>" +
                        "Mensaje: " + sPVError + "<br>", "ERROR");
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ConciliacionServicios.");

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA", "ERROR");
        }
    }
    public String encriptarJson(Object clase)
    {

        var sDatosTransaccion = new JavaScriptSerializer().Serialize(clase);
        var plainTextBytesTran = System.Text.Encoding.UTF8.GetBytes(sDatosTransaccion);
        string JsonDatosTransaccion = System.Convert.ToBase64String(plainTextBytesTran);

        return JsonDatosTransaccion;
    }

    public void generarArchivoEtapa(DataSet datosconci, List<secuencias> RespuestaDatos)
    {
        string path = @"c:\ArchivosConciliacion\"; 
        string cab = "", det = "", nomArchivo = "", rutacompleta= "", secuenciaEntidad = "", secuenciaPago = "";

        Directory.CreateDirectory(path);
        StreamWriter objWrite = null;

        if (datosconci.Tables["Table"].Rows.Count > 0 && datosconci.Tables["Table1"].Rows.Count > 0)
        {
            if (datosconci.Tables["Table"].Rows.Count > 0)
            {
                foreach (DataRow dr in datosconci.Tables["Table"].Rows)
                {
                    cab = dr["DATOS_CABECERA"].ToString();
                    nomArchivo = dr["NOMBRE_ARCHIVO"].ToString();
                }

                rutacompleta = path + nomArchivo;

                objWrite = new StreamWriter(rutacompleta);
                objWrite.WriteLine(cab + "\n");
            }
            if (datosconci.Tables["Table1"].Rows.Count > 0)
            {
                foreach (DataRow dr in datosconci.Tables["Table1"].Rows)
                {
                    for (int j = 0; j < RespuestaDatos.Count; j++)
                    {
                        secuenciaEntidad = RespuestaDatos[j].secEntidad;
                        secuenciaPago = RespuestaDatos[j].secCREA;
                        if (secuenciaPago.Equals(dr["SECUENCIA_PAGO"].ToString()))
                        {
                            det = dr["DATOS_DETALLE"].ToString() + secuenciaEntidad;
                            objWrite.WriteLine(det + "\n");
                        }
                    }

                }
            }
            objWrite.Close();
            Response.Redirect("~/printxls.aspx?archivo=" + path + "\\" + nomArchivo);
        }
        else        
            OKMessageBox1.ShowMessage("No existen datos para realizar la conciliación", "IMPORTANTE");        
    }

    public void generarArchivoCisnergia(DataSet datosconci, List<secuencias> RespuestaDatos)
    {
        string path = @"c:\ArchivosConciliacion\";
        string cab = "", det = "", nomArchivo = "", rutacompleta = "", secuenciaEntidad = "", secuenciaPago = "", secuenciaGrupo="";

        Directory.CreateDirectory(path);
        StreamWriter objWrite = null; 
        if (datosconci.Tables["Table1"].Rows.Count > 0)
        {
            nomArchivo = "AJUSTES_"+RespuestaDatos[0].secGrupo + ".csv";
            rutacompleta = path + nomArchivo;
            objWrite = new StreamWriter(rutacompleta);

            foreach (DataRow dr in datosconci.Tables["Table1"].Rows)
            {
                for (int j = 0; j < RespuestaDatos.Count; j++)
                {
                    secuenciaEntidad = RespuestaDatos[j].secEntidad;
                    secuenciaGrupo = RespuestaDatos[j].secGrupo;
                    secuenciaPago = RespuestaDatos[j].secCREA;
                    if (dr["FORMA_PAGO"].ToString().Equals("P"))
                    {
                        if (secuenciaPago.Equals(dr["SECUENCIA_PAGO"].ToString()))
                        {
                            det = dr["FORMA_PAGO"].ToString() + "," + dr["OBLIGACION_CLIENTE"].ToString() + "," + dr["NOMBRE_CLIENTE"].ToString() + "," + secuenciaGrupo + "," + secuenciaEntidad + "," + dr["VALOR_PAGADO"].ToString() + "," + dr["FECHA_RECAUDACION"].ToString() + "," + dr["CANAL_PAGO"].ToString() + "," + dr["REFERENCIA"].ToString();
                            objWrite.WriteLine(det + "\n");
                        }
                    }
                    if (dr["FORMA_PAGO"].ToString().Equals("R"))
                    {
                        if (secuenciaPago.Equals(dr["SECUENCIA_PAGO"].ToString()))
                        {
                            det = dr["FORMA_PAGO"].ToString() + "," + dr["OBLIGACION_CLIENTE"].ToString() + "," + dr["NOMBRE_CLIENTE"].ToString() + "," + secuenciaEntidad + "," + dr["FECHA_RECAUDACION"].ToString();
                            objWrite.WriteLine(det + "\n");
                        }
                    }
                }
            }
        }
        objWrite.Close();
        Response.Redirect("~/printxls.aspx?archivo=" + path + "\\" + nomArchivo);        
    }

    public string generarArchivoBanred(string snomInicial, DataSet datosconci)
    {
        string reporte = "";
        try
        {
            string path = @"c:\ArchivosConciliacion\";
            string cab = "", field1 = "", nomArchivo = "", rutacompleta = "";

            Directory.CreateDirectory(path);
            StreamWriter objWrite = null;
            if (datosconci.Tables["Table1"].Rows.Count > 0)
            {
                nomArchivo = snomInicial + txtFechaInicial.Text.Replace('/', '_').Replace('\\', '_') + ".csv";
                rutacompleta = path + nomArchivo;
                //objWrite = new StreamWriter(rutacompleta);
                objWrite = new StreamWriter(rutacompleta, false, System.Text.Encoding.UTF8);

                // iNGRESA LOS DATOS DE LA CABECERA
                foreach (DataRow dr in datosconci.Tables["Table"].Rows)
                {
                    field1 = "";
                    foreach (DataColumn dc in datosconci.Tables["Table"].Columns)
                    {
                        field1 += (dr[dc].ToString() + ";");
                    }
                    var lenField = field1.Length;
                    if (lenField > 0) lenField -= 1;
                    objWrite.WriteLine(field1.Substring(0, lenField));
                }

                // INGRESA DETALLE
                foreach (DataRow dr in datosconci.Tables["Table1"].Rows)
                {
                    field1 = "";
                    foreach (DataColumn dc in datosconci.Tables["Table1"].Columns)
                    {
                        field1 += (dr[dc].ToString() + ";");
                    }
                    var lenField = field1.Length;
                    if (lenField > 0) lenField -= 1;
                    objWrite.WriteLine(field1.Substring(0, lenField));
                }
            }
            objWrite.Close();
            reporte = rutacompleta;
            //Response.Redirect("~/printxls.aspx?archivo=" + path + "\\" + nomArchivo);
        }
        catch
        {         
        }
        return reporte;
    }

    public string generarZip(string name, List<string> files)
    {
        string respuesta = "";
        string path = @"c:\ArchivosConciliacion\" + name + ".zip";
        // Create FileStream for output ZIP archive
        using (FileStream zipFile = File.Open(path, FileMode.Create))
        {
            using (var archive = new Archive(new ArchiveEntrySettings()))
            {                
                foreach (var file in files)
                {
                    // File to be added to archive
                    FileStream source = File.Open(file, FileMode.Open, FileAccess.Read);
                    var nameFile = file.Split('\\');
                    archive.CreateEntry(nameFile[nameFile.Length - 1], source);                    
                }
                // ZIP file
                archive.Save(zipFile);
            }            
        }
        return path;
    }

    public void generarArchivoFarmasol(DataSet datosconci)
    {
        string path = @"c:\ArchivosConciliacion\";
        string cab = "", det = "", nomArchivo = "", rutacompleta = "", secuenciaEntidad = "", secuenciaPago = "", secuenciaGrupo = "";

        Directory.CreateDirectory(path);
        StreamWriter objWrite = null;

        string sIP = Request.UserHostAddress;

        if (sIP == "::1")
        {
            sIP = "127.0.0.1";
        }
        string fic = r.pathTemp + @"temp\Movimiento_" + sIP;

        if (datosconci.Tables["Table1"].Rows.Count > 0)
        {
            nomArchivo = "RPT_FARMASOL" + ".csv";
            rutacompleta = path + nomArchivo;
            objWrite = new StreamWriter(rutacompleta);


            var wbCabecera = new XLWorkbook();
            int aux1 = 1;
            var worksheet = wbCabecera.Worksheets.Add("MOVIMIENTOS");
            worksheet.Cell("B" + aux1).SetValue("DETALLE DE MOVIMIENTOS").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
            worksheet.Range("B" + aux1, "M" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            aux1++;
            worksheet.Cell("B" + aux1).InsertTable(datosconci.Tables[1].AsEnumerable());
            worksheet.Columns().AdjustToContents();

            wbCabecera.SaveAs(fic + "\\Movimiento_" + sIP + ".xlsx");

            Response.Redirect("~/printxls.aspx?archivo=" + fic + "\\Movimiento_" + sIP + ".xlsx");
            //Response.Redirect("~/printxls.aspx?archivo=" + fic + "\\RPT_FARMASOL" + sIP + ".xlsx");

            /*foreach (DataRow dr in datosconci.Tables["Table1"].Rows)
            {
                
                    
                    if (dr.ItemArray[0].ToString().Equals("P"))
                    {
                        //if (secuenciaPago.Equals(dr["SECUENCIA_PAGO"].ToString()))
                        //{
                            det = dr["FORMA_PAGO"].ToString() + "," + dr["OBLIGACION_CLIENTE"].ToString() + "," + dr["NOMBRE_CLIENTE"].ToString() + "," + secuenciaGrupo + "," + secuenciaEntidad + "," + dr["VALOR_PAGADO"].ToString() + "," + dr["FECHA_RECAUDACION"].ToString() + "," + dr["CANAL_PAGO"].ToString() + "," + dr["REFERENCIA"].ToString();
                            objWrite.WriteLine(det + "\n");
                        //}
                    }
                    if (dr.ItemArray[0].ToString().Equals("R"))
                    {
                        if (secuenciaPago.Equals(dr["SECUENCIA_PAGO"].ToString()))
                        {
                            det = dr["FORMA_PAGO"].ToString() + "," + dr["OBLIGACION_CLIENTE"].ToString() + "," + dr["NOMBRE_CLIENTE"].ToString() + "," + secuenciaEntidad + "," + dr["FECHA_RECAUDACION"].ToString();
                            objWrite.WriteLine(det + "\n");
                        }
                    }
                
            }*/
        }
        objWrite.Close();
        //Response.Redirect("~/printxls.aspx?archivo=" + path + "\\" + nomArchivo);
    }

    public void generarArchivoGadGualaceo(DataSet datosconci)
    {
        string path = @"c:\ArchivosConciliacion\";
        string cab = "", det = "", nomArchivo = "", rutacompleta = "", secuenciaEntidad = "", secuenciaPago = "", secuenciaGrupo = "";

        Directory.CreateDirectory(path);
        StreamWriter objWrite = null;

        string sIP = Request.UserHostAddress;

        if (sIP == "::1")
        {
            sIP = "127.0.0.1";
        }
        string fic = r.pathTemp + @"temp\Movimiento_" + sIP;

        try
        {
            if (datosconci.Tables["Table1"].Rows.Count > 0)
            {
                nomArchivo = "RPT_GADGUALACEO" + ".csv";
                rutacompleta = path + nomArchivo;
                objWrite = new StreamWriter(rutacompleta);


                var wbCabecera = new XLWorkbook();
                int aux1 = 1;
                var worksheet = wbCabecera.Worksheets.Add("MOVIMIENTOS");
                worksheet.Cell("B" + aux1).SetValue("DETALLE DE MOVIMIENTOS").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("B" + aux1, "M" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                aux1++;
                worksheet.Cell("B" + aux1).InsertTable(datosconci.Tables[1].AsEnumerable());
                worksheet.Columns().AdjustToContents();

                wbCabecera.SaveAs(fic + "\\Movimiento_" + sIP + ".xlsx");

                Response.Redirect("~/printxls.aspx?archivo=" + fic + "\\Movimiento_" + sIP + ".xlsx");

            }
            objWrite.Close();
        }
        catch (Exception e) {
            StackTrace st = new StackTrace(e, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + e.Message + "Número Línea: " + linea + " Proyecto: ConciliacionServicios.");

           
        }
    }

    public void generarArchivoPrefecturaAzuay(DataSet datosconci)
    {
        string path = @"c:\ArchivosConciliacion\";
        string cab = "", det = "", nomArchivo = "", rutacompleta = "", secuenciaEntidad = "", secuenciaPago = "", secuenciaGrupo = "";

        Directory.CreateDirectory(path);
        StreamWriter objWrite = null;

        string sIP = Request.UserHostAddress;

        if (sIP == "::1")
        {
            sIP = "127.0.0.1";
        }
        string fic = r.pathTemp + @"temp\Movimiento_" + sIP;

        try
        {
            if (datosconci.Tables["Table1"].Rows.Count > 0)
            {
                nomArchivo = "RPT_PREFECTURA_AZUAY" + ".csv";
                rutacompleta = path + nomArchivo;
                objWrite = new StreamWriter(rutacompleta);


                var wbCabecera = new XLWorkbook();
                int aux1 = 1;
                var worksheet = wbCabecera.Worksheets.Add("MOVIMIENTOS");
                worksheet.Cell("B" + aux1).SetValue("DETALLE DE MOVIMIENTOS").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("B" + aux1, "M" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                aux1++;
                worksheet.Cell("B" + aux1).InsertTable(datosconci.Tables[1].AsEnumerable());
                worksheet.Columns().AdjustToContents();

                wbCabecera.SaveAs(fic + "\\Movimiento_" + sIP + ".xlsx");

                Response.Redirect("~/printxls.aspx?archivo=" + fic + "\\Movimiento_" + sIP + ".xlsx");

            }
            objWrite.Close();
        }
        catch (Exception e)
        {
            StackTrace st = new StackTrace(e, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + e.Message + "Número Línea: " + linea + " Proyecto: ConciliacionServicios.");


        }



    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Diagnostics;
using System.Web.Script.Serialization;

namespace CapaDatosGeneradorReportes
{
    public class clsGeneral : clsConectar
    {
        public objGeneral objp;
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public clsGeneral(objGeneral Obj)
            : base(Obj)
        {
            objp = Obj;
        }

        public clsGeneral(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        {
            objp = new objGeneral();
        }

        public DataSet CargarGeneral(string sCampos, string sTable, string sCondicion, string sOrdenar, out string sError)
        {
            OracleCommand comando = new OracleCommand("lstlistado", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("camposp", OracleDbType.NVarchar2, 200)).Value = sCampos;
            comando.Parameters.Add(new OracleParameter("tablap", OracleDbType.NVarchar2, 200)).Value = sTable;
            comando.Parameters.Add(new OracleParameter("condicionp", OracleDbType.NVarchar2, 200)).Value = sCondicion;
            comando.Parameters.Add(new OracleParameter("ordenarp", OracleDbType.NVarchar2, 200)).Value = sOrdenar;
            return DevolverDataSet(comando, out sError);
        }
        public DataSet cargarSQL(string sSQL, out string sError)
        {
            OracleCommand comando = new OracleCommand();
            comando.Connection = cn;
            comando.CommandType = CommandType.Text;
            comando.CommandText = sSQL;
            return DevolverDataSet(comando, out sError);
        }
        public Boolean grabarSQL(string sSQL, out string sError)
        {
            OracleCommand comando = new OracleCommand();
            comando.Connection = cn;
            comando.CommandType = CommandType.Text;
            comando.CommandText = sSQL;
            return GrabarActualizarEliminar(comando, out sError);
        }

        public DataSet cargarColegios(string sCodigoColegio, out string sError)
        {
            OracleCommand comando = new OracleCommand("lstcolegios", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigocolegiop", OracleDbType.NVarchar2, 20)).Value = sCodigoColegio;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet cargarTipoSangre(out string sError)
        {
            OracleCommand comando = new OracleCommand("public.lsttiposangre", cn);
            comando.CommandType = CommandType.StoredProcedure;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargaP_LISTAR_PERIODOS(string sCodigoEmpresa, string sCodigoSucursal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONTABILIDAD.P_LISTAR_PERIODOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add("C_LISTARPERIODOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosNiveles(string sModulo, string sCodigoPer, string sCodigoEmp, string sCodigoSuc, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.devolver_niveles", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("modulop", OracleDbType.NVarchar2)).Value = sModulo;
            comando.Parameters.Add(new OracleParameter("periodop", OracleDbType.NVarchar2)).Value = sCodigoPer;
            comando.Parameters.Add(new OracleParameter("empresap", OracleDbType.NVarchar2)).Value = sCodigoEmp;
            comando.Parameters.Add(new OracleParameter("sucursalp", OracleDbType.NVarchar2)).Value = sCodigoSuc;
            comando.Parameters.Add("C_NIVELES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargarDatosPlancuentasNormal(string sCodigoPer, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoMoneda, string sCodigoTipoCuenta,
                                                    string sNumeroCuenta, string sNombreCuenta, string sMovimiento, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.lstplancuentasnormal", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("periodop", OracleDbType.NVarchar2)).Value = sCodigoPer;
            comando.Parameters.Add(new OracleParameter("empresap", OracleDbType.NVarchar2)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("sucursalp", OracleDbType.NVarchar2)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("codigomoneda", OracleDbType.NVarchar2)).Value = sCodigoMoneda;
            comando.Parameters.Add(new OracleParameter("codigotipocuenta", OracleDbType.NVarchar2)).Value = sCodigoTipoCuenta;
            comando.Parameters.Add(new OracleParameter("cuentanumero", OracleDbType.NVarchar2)).Value = sNumeroCuenta;
            comando.Parameters.Add(new OracleParameter("cuentanombre", OracleDbType.NVarchar2)).Value = sNombreCuenta;
            comando.Parameters.Add(new OracleParameter("movimiento", OracleDbType.NVarchar2)).Value = sMovimiento;
            comando.Parameters.Add("C_PLANCUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargarGeneralExcel(out string sError)
        {
            OracleCommand comando = new OracleCommand("zllenar", cn);
            comando.CommandType = CommandType.StoredProcedure;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CONSULTAS(string sCodUsuario, string sCodGrupRep, string sCodOrden, string sConsulta, out string sError)
        {
            OracleCommand comando = new OracleCommand("pk_generador_reportes.p_ejecuta_reportes", cn);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            comando.Parameters.Add(new OracleParameter("Pv_Grupo_Reporte", OracleDbType.NVarchar2, 200)).Value = sCodGrupRep;
            comando.Parameters.Add(new OracleParameter("Pn_Numero_Reporte", OracleDbType.Decimal)).Value = sCodOrden;

            comando.Parameters.Add(new OracleParameter("Pv_Consulta", OracleDbType.Clob)).Value = sConsulta;

            comando.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter0 = comando.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramter0.Direction = ParameterDirection.Output;


            return DevolverDataSet(comando, out sError);
        }

        public Boolean InsertAudiConsulasReporteadorApi(string codigoUsuario, string codGrupo, string orden, string terminal, string jsonRequest, string descripcion, out int codigoReporte)
        {
            Boolean insert = false;
            OracleTransaction myTrans = null;

            try
            {
                cn.Open();
                myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

                // Obtener el siguiente valor de codigo_reporte
                string sqlGetSequence = "SELECT COALESCE(MAX(codigo_reporte), 0) + 1 AS sequence FROM coopcrea.audi_consultas_reporteador";
                OracleCommand cmdSeq = new OracleCommand(sqlGetSequence, cn);
                cmdSeq.Transaction = myTrans;
                object result = cmdSeq.ExecuteScalar();
                codigoReporte = Convert.ToInt32(result);


                var serializer = new JavaScriptSerializer();
                var jsonObject = serializer.Deserialize<Dictionary<string, object>>(jsonRequest);

                // Modificar el valor
                jsonObject["cod_reporte"] = codigoReporte; // Nuevo valor

                // Convertir de nuevo a JSON
                string nuevoJsonString = serializer.Serialize(jsonObject);

                // Insertar en AUDI_CONSULTAS_REPORTEADOR
                string sqlInsert = @"INSERT INTO coopcrea.audi_consultas_reporteador (
                                        codigo_reporte,
                                        fecha_sistema,
                                        codigo_usuario,
                                        codigo_grupo,
                                        orden,
                                        fecha_inicio,
                                        terminal,
                                        request,
                                        tipo_sitio,
                                        descripcion
                                    ) VALUES (
                                        :codigoreporte,
                                        sysdate,
                                        :codigousuario,
                                        :codigogrupo,
                                        :orden,
                                        sysdate,
                                        :terminal,
                                        :request,
                                        :tipositio,
                                        :descripcion
                                    )";

                OracleCommand cmdInsert = new OracleCommand(sqlInsert, cn);
                cmdInsert.BindByName = true;


                cmdInsert.Transaction = myTrans;
                cmdInsert.Parameters.Add(":codigoReporte", OracleDbType.Decimal, codigoReporte, ParameterDirection.Input); // NUMBER(10)
                cmdInsert.Parameters.Add(":codigoUsuario", OracleDbType.Decimal, codigoUsuario, ParameterDirection.Input); // NUMBER(5)
                cmdInsert.Parameters.Add(":codigoGrupo", OracleDbType.NVarchar2, codGrupo, ParameterDirection.Input); // VARCHAR2(3)
                cmdInsert.Parameters.Add(":orden", OracleDbType.Decimal, orden, ParameterDirection.Input); // NUMBER(3)
                //cmdInsert.Parameters.Add(":fechaInicio", OracleDbType.Date, DateTime.Now, ParameterDirection.Input); // DATE
                cmdInsert.Parameters.Add(":terminal", OracleDbType.NVarchar2, terminal, ParameterDirection.Input); // VARCHAR2(100)
                cmdInsert.Parameters.Add(":request", OracleDbType.NVarchar2, nuevoJsonString, ParameterDirection.Input); // VARCHAR2(100)
                cmdInsert.Parameters.Add(":tipoSitio", OracleDbType.NChar, "A", ParameterDirection.Input); // CHAR(1)
                cmdInsert.Parameters.Add(":descripcion", OracleDbType.NVarchar2, descripcion, ParameterDirection.Input); // VARCHAR2(250)

                int rowsAffected = cmdInsert.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    myTrans.Commit();
                    insert = true;
                }
                else
                {
                    myTrans.Rollback();
                    throw new Exception("No se pudo insertar en la tabla COOPCREA.AUDI_CONSULTAS_REPORTEADOR.");
                }
            }
            catch (Exception ex)
            {
                if (myTrans != null)
                {
                    try
                    {
                        myTrans.Rollback();
                    }
                    catch (Exception rollbackEx)
                    {
                        log.Error("Error en rollback: " + rollbackEx.Message);
                    }
                }

                // Captura de StackTrace para obtener detalles del error
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName() ?? "Desconocido";
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                string sError = $"Exception CAPA: {ex.Message} | Método: {nombreMetodo} | Línea: {linea} | Columna: {columna} | Archivo: {fileName}";

                insert = false;

                // Lanza una nueva excepción con la información detallada
                throw new Exception(sError, ex);
            }
            finally
            {
                if (cn.State == ConnectionState.Open)
                    cn.Close();
            }

            return insert;
        }

        //--En caso de exitir error al consumir el API
        public Boolean UpdateReportApi(string observaciones, int codigoReporte)
        {
            Boolean update = false;
            OracleTransaction myTrans = null;

            try
            {
                cn.Open();
                myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

                // Insertar en AUDI_CONSULTAS_REPORTEADOR
                string sqlUpdate = @"UPDATE coopcrea.AUDI_CONSULTAS_REPORTEADOR SET OBSERVACION = :observacion WHERE CODIGO_REPORTE = :codigo_reporte";

                OracleCommand cmdUpdate = new OracleCommand(sqlUpdate, cn);
                cmdUpdate.BindByName = true;


                cmdUpdate.Transaction = myTrans;
                cmdUpdate.Parameters.Add(":observacion", OracleDbType.NVarchar2, observaciones, ParameterDirection.Input);
                cmdUpdate.Parameters.Add(":codigo_reporte", OracleDbType.Decimal, codigoReporte, ParameterDirection.Input);

                int rowsAffected = cmdUpdate.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    myTrans.Commit();
                    update = true;
                    log.Info("Se actualizó correctamente el reporte con código: " + codigoReporte);
                }
                else
                {
                    myTrans.Rollback();
                    throw new Exception("No se pudo actualizar en la tabla COOPCREA.AUDI_CONSULTAS_REPORTEADOR.");
                }
            }
            catch (Exception ex)
            {
                if (myTrans != null)
                {
                    try
                    {
                        myTrans.Rollback();
                    }
                    catch (Exception rollbackEx)
                    {
                        log.Error("Error en rollback: " + rollbackEx.Message);
                    }
                }

                // Captura de StackTrace para obtener detalles del error
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName() ?? "Desconocido";
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                string sError = $"Exception CAPA: {ex.Message} | Método: {nombreMetodo} | Línea: {linea} | Columna: {columna} | Archivo: {fileName}";

                update = false;

                // Lanza una nueva excepción con la información detallada
                throw new Exception(sError, ex);
            }
            finally
            {
                if (cn.State == ConnectionState.Open)
                    cn.Close();
            }

            return update;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;
using System.IO;
using CapaDeDatos;

namespace CapaDatosGeneradorReportes
{
    public class clsReportes : clsConectar
    {
        objGeneral objp;
        public clsReportes(objGeneral Obj)
            : base(Obj)
        {
            objp = Obj;
        }
        public clsReportes(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        {
            objp = new objGeneral();
        }
        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            //return DevolverDatasetFunciones(myCMD, out sError);
            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }
        public DataSet CargarDatosReportes(string sCodigo, string sCodigoRep, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_GENERADOR_REPORTES.lstgruposreportes", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("p_codigo_grupo", OracleDbType.NVarchar2, 200)).Value = sCodigo;
            comando.Parameters.Add(new OracleParameter("codigorep", OracleDbType.NVarchar2, 200)).Value = sCodigoRep;
            comando.Parameters.Add("c_grupos_rep", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("c_reportes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }
        public DataSet CargarDatosReportesUsuarios(string sCodigoUsuario, string sCodigo, string sCodigoRep, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_GENERADOR_REPORTES.lstgruposreportesusuarios", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigousuariop", OracleDbType.NVarchar2, 200)).Value = sCodigoUsuario;
            comando.Parameters.Add(new OracleParameter("codigop", OracleDbType.NVarchar2, 200)).Value = sCodigo;
            comando.Parameters.Add(new OracleParameter("codigorep", OracleDbType.NVarchar2, 200)).Value = sCodigoRep;
            comando.Parameters.Add("c_grupos_rep", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("c_reportes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }
        public Boolean GrabarDatosGruposReportes(string sCodigo, string sNombre, string sTipo, out string sMensaje, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_GENERADOR_REPORTES.ingmodele_grupos_reportes", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigop", OracleDbType.NVarchar2, 20)).Value = sCodigo;
            comando.Parameters.Add(new OracleParameter("nombrep", OracleDbType.NVarchar2, 200)).Value = sNombre;
            comando.Parameters.Add(new OracleParameter("tipo", OracleDbType.NVarchar2, 12)).Value = sTipo;
            OracleParameter paramter1 = comando.Parameters.Add("mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean bb = GrabarActualizarEliminar(comando, out sError);
            sMensaje = paramter1.Value.ToString();
            return bb;
        }
        public Boolean GrabarDatosConsultasReportes(string sCodigoGrupo, string sOrden, string sNombreReporte,
                                                    string sConsultaSQL, string sTituloReporte, string sTipo, out string sMensaje,
                                                    out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_GENERADOR_REPORTES.ingmodele_consultas_reportes", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigogrupop", OracleDbType.NVarchar2, 20)).Value = sCodigoGrupo;
            comando.Parameters.Add(new OracleParameter("ordenp", OracleDbType.NVarchar2, 20)).Value = sOrden;
            comando.Parameters.Add(new OracleParameter("nombrereportep", OracleDbType.NVarchar2, 200)).Value = sNombreReporte;
            comando.Parameters.Add(new OracleParameter("consultasqlp", OracleDbType.Clob)).Value = sConsultaSQL;
            comando.Parameters.Add(new OracleParameter("tituloreportep", OracleDbType.NVarchar2, 200)).Value = sTituloReporte;
            comando.Parameters.Add(new OracleParameter("tipo", OracleDbType.NVarchar2, 12)).Value = sTipo;
            OracleParameter paramter1 = comando.Parameters.Add("mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean bb = GrabarActualizarEliminar(comando, out sError);
            sMensaje = paramter1.Value.ToString();
            return bb;
        }
        public DataSet CargarDatosReportesEspeciales(string sCodigoEmpresa, string sCodigoUsuario, string sMeses, string sCodigoPeriodo,
                                                     string sConsolidado, string sCodigoSucursal, string sTipobalance, string sNivel, string sConsideraCierre,
                                                     string sCuentaInicio, string sCuentaFinal, string sMensual, string sCuentaCero, string sGrupoAxuliar,
                                                     out string sMensaje, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_GENERADOR_REPORTES.P_REP_ESPECIALES", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            comando.Parameters.Add(new OracleParameter("pv_meses", OracleDbType.NVarchar2, 200)).Value = sMeses;
            comando.Parameters.Add(new OracleParameter("Pv_periodo", OracleDbType.NVarchar2, 200)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("Pn_consolidado", OracleDbType.Decimal)).Value = sConsolidado;
            comando.Parameters.Add(new OracleParameter("Pv_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("Pv_tipo_balance", OracleDbType.NVarchar2, 200)).Value = sTipobalance;
            comando.Parameters.Add(new OracleParameter("Pn_Nivel", OracleDbType.Decimal)).Value = sNivel;
            comando.Parameters.Add(new OracleParameter("Pn_considera_cierre", OracleDbType.Decimal)).Value = sConsideraCierre;
            comando.Parameters.Add(new OracleParameter("Pv_cuenta_inicial", OracleDbType.NVarchar2, 200)).Value = sCuentaInicio;
            comando.Parameters.Add(new OracleParameter("Pv_cuenta_final", OracleDbType.NVarchar2, 200)).Value = sCuentaFinal;
            comando.Parameters.Add(new OracleParameter("Pn_mensual", OracleDbType.Decimal)).Value = sMensual;
            comando.Parameters.Add(new OracleParameter("Pn_Cuentas_cero", OracleDbType.Decimal)).Value = sCuentaCero;
            comando.Parameters.Add(new OracleParameter("Pn_Grupo_Auxiliar", OracleDbType.NVarchar2, 200)).Value = sGrupoAxuliar;
            OracleParameter paramter1 = comando.Parameters.Add("lv_mensaje", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            comando.Parameters.Add("c_balance", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(comando, out sError);
            if (sError.Trim().Length == 0)
                sMensaje = paramter1.Value.ToString();
            else
                sMensaje = sError;
            return dt;
        }
        public DataSet CargarDatosReportesEspecialesCompro(string sCodigoEmpresa, string sCodigoUsuario, string sCodigoPeriodo,
                                                     string sConsolidado, string sCodigoSucursal, string sNivel, string sCuentaInicio,
                                                     string sCuentaFinal, string sFechaInicio, string sFechaFinal,
                                                     out string sMensaje, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_GENERADOR_REPORTES.P_BALANCE_COMPROB", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            comando.Parameters.Add(new OracleParameter("Pv_periodo", OracleDbType.NVarchar2, 200)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("Pn_consolidado", OracleDbType.Decimal)).Value = sConsolidado;
            comando.Parameters.Add(new OracleParameter("Pv_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("Pn_Nivel", OracleDbType.Decimal)).Value = sNivel;
            comando.Parameters.Add(new OracleParameter("Pv_cuenta_inicial", OracleDbType.NVarchar2, 200)).Value = sCuentaInicio;
            comando.Parameters.Add(new OracleParameter("Pv_cuenta_final", OracleDbType.NVarchar2, 200)).Value = sCuentaFinal;
            comando.Parameters.Add(new OracleParameter("Pv_Fecha_inicial", OracleDbType.NVarchar2, 200)).Value = sFechaInicio;
            comando.Parameters.Add(new OracleParameter("Pv_Fecha_Final", OracleDbType.NVarchar2, 200)).Value = sFechaFinal;
            OracleParameter paramter1 = comando.Parameters.Add("lv_mensaje", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            comando.Parameters.Add("c_comprob", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(comando, out sError);
            if (sError.Trim().Length == 0)
                sMensaje = paramter1.Value.ToString();
            else
                sMensaje = sError;
            return dt;
        }
        public DataSet sacarEmpresaSusursalAgenciaUsuarioPeriodo(string sCodigoPeriodo, string sCodigoEmpresa, string sCodigoSucursal,
                                    string sCodigoAgencia, string sCodigoUsuario, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.printperempsucageuser", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            comando.Parameters.Add(new OracleParameter("codigousuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            comando.Parameters.Add("C_PRINT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }
        public DataSet CargarDatosP_CUADRE_FINANCIERO_CONTABLE(string sCodigoEmpresa, string sFecha, string sCodigoUsuario,
                                                                string sConsolida, string sSucuIni, string sSucuFin,
                                                                out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_CUADRE_FINANCIERO_CONTABLE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaGenera", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha));
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Consolida", OracleDbType.Decimal)).Value = sConsolida;
            myCMD.Parameters.Add(new OracleParameter("Pn_Sucursal_Ini", OracleDbType.Decimal)).Value = sSucuIni;
            myCMD.Parameters.Add(new OracleParameter("Pn_Sucursal_Fin", OracleDbType.Decimal)).Value = sSucuFin;
            myCMD.Parameters.Add("c_datos_fin_cont", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString();
            return dt;
        }
        public DataSet CargarDatosP_CONSULTA_CREDITOS(string sFiltro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GENERADOR_REPORTES.P_CONSULTA_CREDITOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_filtro_nombres", OracleDbType.NVarchar2)).Value = sFiltro;
            myCMD.Parameters.Add("C_LISTA_CRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }
        public DataSet CargarDatosP_RECUPERA_CREDITO(string sNumCredito, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GENERADOR_REPORTES.P_RECUPERA_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = Convert.ToDecimal(sNumCredito);
            myCMD.Parameters.Add("C_CABECERA_CRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TABLA_VARIABLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }
        public DataSet CargarDatos_TEMP_R01(string sCodigoEmpresa, string sFecha_Inicial, string sFecha_Final, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REPORTES_SEPS.R01", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodigoEmpresa);
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Inicial));//new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha_Inicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Final));//new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha_Final).ToString("dd/MM/yyyy")));
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().Equals("null") ? "" : paramter1.Value.ToString();
            return dt;

        }
        public DataSet CargarDatos_TEMP_R02(string sCodigoEmpresa, string sFecha_Inicial, string sFecha_Final, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REPORTES_SEPS.R02", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodigoEmpresa);
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Inicial));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Final));
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.Varchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().Equals("null") ? "" : paramter1.Value.ToString();
            return dt;
        }
        public DataSet CargarDatos_TEMP_R04(string sCodigoEmpresa, string sFecha_Final, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REPORTES_SEPS.R04", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodigoEmpresa);
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Final));
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.Varchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().Equals("null") ? "" : paramter1.Value.ToString();
            return dt;
        }
        public DataSet CargarDatos_TEMP_R05(string sCodigoEmpresa, string sFecha_Inicial, string sFecha_Final, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REPORTES_SEPS.R05", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodigoEmpresa);
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Inicial));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Final));
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.Varchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().Equals("null") ? "" : paramter1.Value.ToString();
            return dt;

        }
        public DataSet CargarDatos_TEMP_R06(string sCodigoEmpresa, string sFecha_Inicial, string sFecha_Final, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REPORTES_SEPS.R06", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodigoEmpresa);
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Inicial));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Final));
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.Varchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().Equals("null") ? "" : paramter1.Value.ToString();
            return dt;

        }
        public DataSet CargarDatos_TEMP_R07(string sCodigoEmpresa, string sFecha_Inicial, string sFecha_Final, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REPORTES_SEPS.R07", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodigoEmpresa);
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Inicial));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Final));
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.Varchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().Equals("null") ? "" : paramter1.Value.ToString();
            return dt;
        }
        public Boolean GrabarDatosP_GRABAR_CREDITO(string sNumCredito, string sCostJudicial, string sNotificacion, string sJudicial,
                                                    string sDebAuto, DataTable dt, out string sError)
        {
            List<Int32> ordOld = dt.AsEnumerable().Select(x => x.Field<Int32>("ORDENCALOLD")).ToList();
            List<Int32> ord = dt.AsEnumerable().Select(x => x.Field<Int32>("ORDENCAL")).ToList();
            List<DateTime> fecIni = dt.AsEnumerable().Select(x => x.Field<DateTime>("FECINICAL")).ToList();
            List<DateTime> fecFin = dt.AsEnumerable().Select(x => x.Field<DateTime>("FECFINCAL")).ToList();
            List<Decimal> sal = dt.AsEnumerable().Select(x => x.Field<Decimal>("SALDOCAL")).ToList();
            List<Decimal> cap = dt.AsEnumerable().Select(x => x.Field<Decimal>("CAPITALCAL")).ToList();
            List<Decimal> inte = dt.AsEnumerable().Select(x => x.Field<Decimal>("INTERESCAL")).ToList();
            List<Decimal> mora = dt.AsEnumerable().Select(x => x.Field<Decimal>("MORACAL")).ToList();
            List<Decimal> dias = dt.AsEnumerable().Select(x => x.Field<Decimal>("DIASINTCAL")).ToList();
            List<Decimal> rubros = dt.AsEnumerable().Select(x => x.Field<Decimal>("RUBROSCAL")).ToList();
            List<Decimal> total = dt.AsEnumerable().Select(x => x.Field<Decimal>("TOTALCAL")).ToList();

            OracleCommand myCMD = new OracleCommand("PK_GENERADOR_REPORTES.P_GRABAR_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            Decimal sDecima;

            myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_costo_judicial", OracleDbType.Decimal)).Value = Decimal.TryParse(sCostJudicial, out sDecima) ? sDecima : 0;
            myCMD.Parameters.Add(new OracleParameter("Pn_notificaciones", OracleDbType.Decimal)).Value = Decimal.TryParse(sNotificacion, out sDecima) ? sDecima : 0;
            myCMD.Parameters.Add(new OracleParameter("Pn_judicial", OracleDbType.Varchar2)).Value = sJudicial;
            myCMD.Parameters.Add(new OracleParameter("Pn_deb_auto", OracleDbType.Varchar2)).Value = sDebAuto;

            OracleParameter param1 = myCMD.Parameters.Add("Pn_orden_old", OracleDbType.Decimal);
            OracleParameter param2 = myCMD.Parameters.Add("Pn_orden", OracleDbType.Decimal);
            OracleParameter param3 = myCMD.Parameters.Add("Pn_fecha_inicial", OracleDbType.Date);
            OracleParameter param4 = myCMD.Parameters.Add("Pn_fecha_final", OracleDbType.Date);
            OracleParameter param5 = myCMD.Parameters.Add("Pn_saldo", OracleDbType.Decimal);
            OracleParameter param6 = myCMD.Parameters.Add("Pn_capital", OracleDbType.Decimal);
            OracleParameter param7 = myCMD.Parameters.Add("Pn_interes", OracleDbType.Decimal);
            OracleParameter param8 = myCMD.Parameters.Add("Pn_mora", OracleDbType.Decimal);
            OracleParameter param9 = myCMD.Parameters.Add("Pn_dias", OracleDbType.Decimal);
            OracleParameter param10 = myCMD.Parameters.Add("Pn_rubros", OracleDbType.Decimal);
            OracleParameter param11 = myCMD.Parameters.Add("Pn_total", OracleDbType.Decimal);

            param1.Direction = ParameterDirection.Input;
            param2.Direction = ParameterDirection.Input;
            param3.Direction = ParameterDirection.Input;
            param4.Direction = ParameterDirection.Input;
            param5.Direction = ParameterDirection.Input;
            param6.Direction = ParameterDirection.Input;
            param7.Direction = ParameterDirection.Input;
            param8.Direction = ParameterDirection.Input;
            param9.Direction = ParameterDirection.Input;
            param10.Direction = ParameterDirection.Input;
            param11.Direction = ParameterDirection.Input;

            param1.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
            param2.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
            param3.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
            param4.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
            param5.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
            param6.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
            param7.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
            param8.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
            param9.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
            param10.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
            param11.CollectionType = OracleCollectionType.PLSQLAssociativeArray;

            param1.Value = ordOld.ToArray();
            param2.Value = ord.ToArray();
            param3.Value = fecIni.ToArray();
            param4.Value = fecFin.ToArray();
            param5.Value = sal.ToArray();
            param6.Value = cap.ToArray();
            param7.Value = inte.ToArray();
            param8.Value = mora.ToArray();
            param9.Value = dias.ToArray();
            param10.Value = rubros.ToArray();
            param11.Value = total.ToArray();

            param1.Size = dt.Rows.Count;
            param2.Size = dt.Rows.Count;
            param3.Size = dt.Rows.Count;
            param4.Size = dt.Rows.Count;
            param5.Size = dt.Rows.Count;
            param6.Size = dt.Rows.Count;
            param7.Size = dt.Rows.Count;
            param8.Size = dt.Rows.Count;
            param9.Size = dt.Rows.Count;
            param10.Size = dt.Rows.Count;
            param11.Size = dt.Rows.Count;

            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            return r;
        }


        public DataSet CargarDatos_WAP(string sFecha_Inicial, string sFecha_Final, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("uif_transacciones", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Inicial));//new OracleDate(Convert.ToDateTime(sFecha_Inicial).ToString("dd/MM/yyyy"));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Final));//new OracleDate(Convert.ToDateTime(sFecha_Final).ToString("dd/MM/yyyy"));

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet CargarDatos_TASAINTERES(string sFecha_Inicial, string sFecha_Final, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANCO_CENTRAL.P_REP_BC_TASA_INTERES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PR_FECHAINI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Inicial));
            myCMD.Parameters.Add(new OracleParameter("PR_FECHAFIN", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Final));

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.Varchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().Equals("null") ? "" : paramter1.Value.ToString();
            return dt;
        }

        /*public DataSet CargarDatos_Balances(string sCodigoEmperesa, string sFecha_Inicial, string sFecha_Final, out string sPvError,  out string sError)
        {
            OracleCommand myCMD = new OracleCommand(" pk_reportes_bc.p_sfps_b11", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmperesa;
            myCMD.Parameters.Add(new OracleParameter("pd_fechainicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Inicial));
            myCMD.Parameters.Add(new OracleParameter("pd_fechafinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Final));

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.Varchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            
            DataSet dt = DevolverDataSet(myCMD, out sError);
            
            sPvError = paramter1.Value.ToString().Equals("null") ? "" : paramter1.Value.ToString();

            return dt;
        }*/


        public DataSet CargarDatos_Balances(string sCuentaIni, string sCuentaFinal, string sFechaIni, string sFechaFin, string sNivel, string sPeriodo,
                                              string sCodEmpresa, string sCodSucursal, string sCodUsuario, string sMaquina, out string spvMensaje, out string sPv_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REPORTES_SEPS.P_BALANCE_COMPROB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("(Pv_Cuenta_Inicial", OracleDbType.NVarchar2, 200)).Value = sCuentaIni;
            myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Final", OracleDbType.NVarchar2, 200)).Value = sCuentaFinal;
            myCMD.Parameters.Add(new OracleParameter("Pv_FechaInicial ", OracleDbType.NVarchar2, 200)).Value = sFechaIni;
            myCMD.Parameters.Add(new OracleParameter("Pv_FechaFinal", OracleDbType.NVarchar2, 200)).Value = sFechaFin;
            myCMD.Parameters.Add(new OracleParameter("Pn_Nivel", OracleDbType.Decimal)).Value = sNivel;
            myCMD.Parameters.Add(new OracleParameter("Pn_Periodo", OracleDbType.Decimal)).Value = sPeriodo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Empresa", OracleDbType.NVarchar2, 200)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_CodigoSucursal", OracleDbType.NVarchar2, 200)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_maquina", OracleDbType.NVarchar2, 200)).Value = sMaquina;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.Varchar2, 2000);
            paramter2.Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.Varchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);


            sPv_Error = paramter1.Value.ToString().Equals("null") ? "" : paramter1.Value.ToString();
            spvMensaje = paramter2.Value.ToString().Equals("null") ? "" : paramter2.Value.ToString();
            return dt;

        }


        public DataSet CargarDatosSaldosProvision(string sCodusuario, string sFechaIni, string sFechaFin, out string sPv_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GENERADOR_REPORTES.P_CUADRE_INTERES_CONTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodusuario;
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Final ", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy"))); ;

            myCMD.Parameters.Add("C_PROVISION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_REVERSION_RECLA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_COBROS_CRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_COBROS_CRE_REV", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CURSOR_TITULOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.Varchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPv_Error = paramter1.Value.ToString().Equals("null") ? "" : paramter1.Value.ToString();
            return dt;

        }

        public Boolean GrabarProvisionConstituida(string sCodEmpresa, string sFechaFinal, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_REPORTES_SEPS.P_GENERA_PROVISION_CONSTITUIDA", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            comando.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy"))); ;

            //OracleParameter paramter1 = comando.Parameters.Add("mensaje", OracleDbType.NVarchar2, 200);
            //paramter1.Direction = ParameterDirection.Output;
            Boolean bb = GrabarActualizarEliminar(comando, out sError);
            //sMensaje = paramter1.Value.ToString();
            return bb;
        }

       
        public Boolean CierreEstructura(string sFecha_Final, out string sPvError, out string sError)
        {
            cn.Open();

            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_REPORTES_SEPS.P_CIERRA_ESTRUCTURAS", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_FechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha_Final).ToString("dd/MM/yyyy"))); ;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sPvError.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                if (sPvError.Length != 0)
                {
                    sPvError = "CIERRE ESTRUCTURA : " + sPvError;
                }
                if (sError.Length != 0)
                {
                    sError = "ERROR CIERRE ESTRUCTURA : " + sError;
                }
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
            
        }
        

        //26/02/2016
        //ReporteEstructuraDatos.aspx
        public DataSet ReporteEstructuraDatos(string sFechaIni, string sFechaFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SEPS.P_D01", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy"))); ;

            OracleParameter parameter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter.Value.ToString().Equals("null") ? "" : parameter.Value.ToString();

            return dt;
        }


        public DataSet ReporteLiquidez(string sCuentaInicial, string sCuentaFinal, string sFechaIni, string sFechaFin, string sNivel, string sPeriodo,
                                        string sCodEmpresa, string sCodSucursal, string sCodUsuario, string sMaquina, out string sPvError, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_REPORTES_SEPS.P_BALANCE_LIQUIDEZ", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pv_Cuenta_Inicial", OracleDbType.NVarchar2, 200)).Value = sCuentaInicial;//1
            comando.Parameters.Add(new OracleParameter("Pv_Cuenta_Final", OracleDbType.NVarchar2, 200)).Value = sCuentaFinal;//999999
            comando.Parameters.Add(new OracleParameter("Pv_FechaInicial", OracleDbType.NVarchar2, 200)).Value = sFechaIni;//auto
            comando.Parameters.Add(new OracleParameter("Pv_FechaFinal", OracleDbType.NVarchar2, 200)).Value = sFechaFin;//auto
            comando.Parameters.Add(new OracleParameter("Pn_Nivel", OracleDbType.Decimal)).Value = sNivel;//ultimo nivel
            comando.Parameters.Add(new OracleParameter("Pn_Periodo", OracleDbType.Decimal)).Value = sPeriodo;//sysdate now
            comando.Parameters.Add(new OracleParameter("Pv_Empresa", OracleDbType.NVarchar2, 200)).Value = sCodEmpresa;//
            comando.Parameters.Add(new OracleParameter("Pv_CodigoSucursal", OracleDbType.NVarchar2, 200)).Value = sCodSucursal;//null
            comando.Parameters.Add(new OracleParameter("Pn_Usuario", OracleDbType.Decimal)).Value = sCodUsuario;//
            comando.Parameters.Add(new OracleParameter("Pv_maquina", OracleDbType.NVarchar2, 200)).Value = sMaquina;//

            OracleParameter paramter1 = comando.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(comando, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //13/04/2016
        //ReporteEstructuraDatos.aspx
        public DataSet ReporteEstructuraSocios(string sFechaIni, string sFechaFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SEPS.P_S01", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy"))); ;

            OracleParameter parameter = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter.Value.ToString().Equals("null") ? "" : parameter.Value.ToString();

            return dt;
        }

        //20/04/2016
        //ReporteSEPSCreditos.aspx
        public DataSet ReporteSepsC01(string sFechaIni, string sFechaFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SEPS.P_C01", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy"))); ;

            OracleParameter parameter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter.Value.ToString().Equals("null") ? "" : parameter.Value.ToString();

            return dt;
        }

        //20/04/2016
        //ReporteSEPSCreditos.aspx
        public DataSet ReporteSepsC02(string sCodEmpresa, string sFechaFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SEPS.P_C02", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy"))); ;

            OracleParameter parameter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter.Value.ToString().Equals("null") ? "" : parameter.Value.ToString();

            return dt;
        }

        //21/04/2016
        //*************************ReporteSEPSCreditos.aspx
        public DataSet ReporteSepsC03(string sCodEmpresa, string sFechaIni, string sFechaFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SEPS.P_C03", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy"))); ;
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy"))); ;

            OracleParameter parameter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter.Value.ToString().Equals("null") ? "" : parameter.Value.ToString();

            return dt;
        }

        //17/05/2016
        //*************************ReporteSEPSCreditos.aspx
        public DataSet Rotef(string sFechaIni, string sFechaFin, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS.P_ROTEF", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_FechaIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy"))); ;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy"))); ;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }


        //03/06/2016
        //*************************ReporteSEPSCreditos.aspx
        public DataSet ReporteSepsC04(string sCodEmpresa, string sFechaFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SEPS.P_C04", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy"))); ;

            OracleParameter parameter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter.Value.ToString().Equals("null") ? "" : parameter.Value.ToString();

            return dt;
        }

        //**************************PARA CLIENETE 10 DE ORACLE
        /*
        public Boolean CierreEstructuraCreditos(string sFecha_Final, out string sPvError, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_ESTRUCTURA_SEPS.P_CIERRA_ESTRUCTURAS", cn);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add(new OracleParameter("Pd_FechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha_Final).ToString("dd/MM/yyyy")));


            OracleParameter paramter2 = comando.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;
            Boolean bb = GrabarActualizarEliminar(comando, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return bb;
        }*/



        //*************************ReporteSEPSCreditos.aspx
        public Boolean CierreEstructuraCreditos(string sFecha_Final, out string sPvError, out string sError)
        {
            cn.Open();

            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SEPS.P_CIERRA_ESTRUCTURAS", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_FechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha_Final).ToString("dd/MM/yyyy"))); ;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sPvError.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                if (sPvError.Length != 0)
                {
                    sPvError = "CIERRE ESTRUCTURA : " + sPvError;
                }
                if (sError.Length != 0)
                {
                    sError = "ERROR CIERRE ESTRUCTURA : " + sError;
                }
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }


        //05/07/2016
        //*************************ReporteProductosFinancieros.aspx
        //reportes
        public DataSet ReporteProductosFinancieros(string sFechaIni, string sFechaFin, string sestado, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANCO_CENTRAL.P_REP_BC_PROD_FINAN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pr_Fechaini", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pr_FechaFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_estado", OracleDbType.NVarchar2, 200)).Value = sestado;//auto

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;

        }

        //***10/08/2016
        //************ReporteSociosClientes.aspx
        public Boolean CierreEstructuraSocios(string sFecha_Final, out string sPvError, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_ESTRUCTURA_SEPS.P_CIERRA_ESTRUCTURAS_S01", cn);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add(new OracleParameter("Pd_FechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha_Final).ToString("dd/MM/yyyy")));


            OracleParameter paramter2 = comando.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;
            Boolean bb = GrabarActualizarEliminar(comando, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return bb;
        }

        //***10/08/2016
        //************ReporteEstructuraDepositos.aspx
        public Boolean CierreEstructuraDepositos(string sFecha_Final, out string sPvError, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_ESTRUCTURA_SEPS.P_CIERRA_ESTRUCTURAS_D01", cn);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add(new OracleParameter("Pd_FechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha_Final).ToString("dd/MM/yyyy")));


            OracleParameter paramter2 = comando.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;
            Boolean bb = GrabarActualizarEliminar(comando, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return bb;
        }

        //***10/08/2016
        //************ReporteEstructuraDepositos.aspx
        public Boolean CierreEstructuraProdFinan(string sFecha_Final, out string sPvError, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_BANCO_CENTRAL.P_CIERRA_BC_PROD_FINAN", cn);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add(new OracleParameter("Pd_FechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha_Final).ToString("dd/MM/yyyy")));


            OracleParameter paramter2 = comando.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;
            Boolean bb = GrabarActualizarEliminar(comando, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return bb;
        }

        //Mantenimiento/SolicitudServicios.aspx
        public DataSet CuadreCartera(string sCodUsuario, string sFechaIni, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GENERADOR_REPORTES.P_CUADRE_CARTERA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_CURSOR_TITULOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUADRE_CARTERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUADRE_CAPTACIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUADRE_PLAZOS_F", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }


        //06/02/2017
        //*************************ReporteInversiones.aspx
        //reportes
        public DataSet ReporteInversionesI01(string sFechaIni, string sFechaFin, string sPeriodo,out string sPv_Error,out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pktes_pf.P_I01", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PD_FECHAINI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PD_FECHAFIN", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PN_PERIODOINI", OracleDbType.Decimal)).Value = sPeriodo;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CI01", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DI01", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPv_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //06/02/2017
        //*************************ReporteInversiones.aspx
        //reportes
        public DataSet ReporteInversionesI02(string sFechaIni, string sFechaFin, out string sPv_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pktes_pf.P_I02", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PD_FECHAINI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PD_FECHAFIN", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CI02", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DI02", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPv_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }


        //06/03/2017
        //********ReporteSEPSCreditoSeg4_5.aspx
        public DataSet ReporteSepsC01Seg4_5(string sFechaIni, string sFechaFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SEPS.P_C01_SEG_4_5", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));

            OracleParameter parameter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter.Value.ToString().Equals("null") ? "" : parameter.Value.ToString();

            return dt;
        }

        //06/03/2017
        //********ReporteSEPSCreditoSeg4_5.aspx
        public DataSet ReporteSepsC02Seg4_5(string sCodEmpresa, string sFechaFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SEPS.P_C02_SEG_4_5", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));

            OracleParameter parameter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter.Value.ToString().Equals("null") ? "" : parameter.Value.ToString();

            return dt;
        }

        //06/03/2017
        //********ReporteSEPSCreditoSeg4_5.aspx
        public Boolean CierreEstructuraSeg4_5(string sFecha_Final, out string sPvError, out string sError)
        {
            cn.Open();

            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SEPS.P_CIERRA_ESTRUC_SEG_4_5", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_FechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha_Final).ToString("dd/MM/yyyy"))); ;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sPvError.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }

        }

        //09/03/2017
        //********ReporteSocios.aspx
        public DataSet ReporteSociosV2(string sFechaIni, string sFechaFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SEPS.P_S01_V_2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));

            OracleParameter parameter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter.Value.ToString().Equals("null") ? "" : parameter.Value.ToString();

            return dt;
        }

        //13/04/2016
        //ReporteEstructuraDatos.aspx
        public DataSet ReporteEstructuraF01(string sFechaIni, string sFechaFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SEPS.P_F01_SERV_FINAN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy"))); ;

            OracleParameter parameter = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter.Value.ToString().Equals("null") ? "" : parameter.Value.ToString();

            return dt;
        }

        public DataSet ReporteSectorizacion(string sFechaIni, string sFechaFin, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANCO_CENTRAL.P_REP_BC_SECTORIZACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_FechaIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }


        public Boolean CargarDeProvision(DataTable dt, out string sPVError, out string sError)
        {
            Boolean r = true;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sPVError = "";
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {


                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                string num_cre = dt.Rows[i]["N1"].ToString();


                if (dt.Rows[i]["N1"].ToString().Length < 1 || dt.Rows[i]["N2"].ToString().Length < 1 || dt.Rows[i]["N3"].ToString().Length < 1 || dt.Rows[i]["N4"].ToString().Length < 1)
                {
                    sPVError = "ERROR EN DATOS, EXISTE CAMPO VACIO";
                    return r;
                }
                else
                {

                    myCMD.CommandText = "PK_ESTRUCTURA_SEPS.P_CARGAR_PROVISION_CONSTITUIDA";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = dt.Rows[i]["N1"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_provision_constituida", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N2"].ToString());
                    myCMD.Parameters.Add(new OracleParameter("Pn_provision_especifica", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N3"].ToString());
                    myCMD.Parameters.Add(new OracleParameter("Pn_provision_requerida", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N4"].ToString());
                    myCMD.Parameters.Add(new OracleParameter("Pd_fecha_corte", OracleDbType.Date)).Value = Convert.ToDateTime(dt.Rows[i]["N5"].ToString());
                    OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 500);
                    paramter1.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPVError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);
                    if (!r && !sPVError.Trim().ToUpper().Equals("NULL"))
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        public Boolean CargarTC5(DataTable dt, string fecha, out string sPVError, out string sError)
        {
            Boolean r = true;
            sPVError = "";
            sError = "";
            cn.Open();
            OracleTransaction myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            try
            {
                OracleCommand getSecuenciaCMD = new OracleCommand();
                getSecuenciaCMD.Transaction = myTrans;
                getSecuenciaCMD.Connection = cn;
                // Obtener SECUENCIA_CARGA
                getSecuenciaCMD.CommandText = @"
                SELECT SECUENCIA_CARGA 
                FROM COOPCREA.temp_c05_tarjetas_credito 
                WHERE FECHA_CARGA = :fecha_carga AND ROWNUM = 1";
                getSecuenciaCMD.CommandType = CommandType.Text;
                getSecuenciaCMD.Parameters.Add(new OracleParameter("fecha_carga", OracleDbType.Date)).Value = Convert.ToDateTime(fecha);

                object secuenciaCargaObj = getSecuenciaCMD.ExecuteScalar();
                if (secuenciaCargaObj == null)
                {
                    sPVError = "No se encontró SECUENCIA_CARGA para la fecha proporcionada";
                    return false;
                }
                decimal secuenciaCarga = Convert.ToDecimal(secuenciaCargaObj);

                OracleCommand deleteCMD = new OracleCommand();
                deleteCMD.Transaction = myTrans;
                deleteCMD.Connection = cn;

                // Comando DELETE
                deleteCMD.CommandText = "DELETE FROM COOPCREA.temp_c05_tarjetas_credito WHERE FECHA_CARGA = :fecha_carga ";
                deleteCMD.CommandType = CommandType.Text;
                deleteCMD.Parameters.Add(new OracleParameter("fecha_carga", OracleDbType.Date)).Value = Convert.ToDateTime(fecha);

                // Ejecutar DELETE
                deleteCMD.ExecuteNonQuery();

                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    OracleCommand insertCMD = new OracleCommand();
                    insertCMD.Transaction = myTrans;
                    insertCMD.Connection = cn;


                    // Comando INSERT
                    insertCMD.CommandText = @"
                    INSERT INTO COOPCREA.temp_c05_tarjetas_credito 
                    (TIPOIDENTIFICACIONSUJETO, IDENTIFICACIONSUJETO, NUMEROTARJETA, MARCATARJETA, CLASETARJETA, FECHAEMISION, FECHAVENCIMIENTO, NUMTARJETASADICIONALES, OFICINACONCESION, TIPOCREDITO, ESTADOREGISTRO, TOTALINGRESOSSUJETO, TOTALEGRESOSSUJETO, FECHA_CARGA, FECHA_SISTEMA, SECUENCIA_CARGA, NUM_REGISTRO)
                    VALUES 
                    (:tipoidentificacionsujeto, :identificacionsujeto, :numerotarjeta, :marcatarjeta, :clasetarjeta, :fechaemision, :fechavencimiento, :numtarjetasadicionales, :oficinaconcesion, :tipocredito, :estadoregistro, :totalingresossujeto, :totalegresossujeto, :fecha_carga, :fecha_sistema, :secuencia_carga, :num_registro)";
                    insertCMD.CommandType = CommandType.Text;
                    insertCMD.Parameters.Add(new OracleParameter("tipoidentificacionsujeto", OracleDbType.Varchar2, 2)).Value = dt.Rows[i]["N1"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("identificacionsujeto", OracleDbType.Varchar2, 15)).Value = dt.Rows[i]["N2"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("numerotarjeta", OracleDbType.Varchar2, 22)).Value = dt.Rows[i]["N3"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("marcatarjeta", OracleDbType.Varchar2, 4)).Value = dt.Rows[i]["N4"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("clasetarjeta", OracleDbType.Varchar2, 4)).Value = dt.Rows[i]["N5"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("fechaemision", OracleDbType.Date)).Value = DateTime.Parse(dt.Rows[i]["N6"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("fechavencimiento", OracleDbType.Date)).Value = DateTime.Parse(dt.Rows[i]["N7"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("numtarjetasadicionales", OracleDbType.Int32)).Value = int.Parse(dt.Rows[i]["N8"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("oficinaconcesion", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["N9"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("tipocredito", OracleDbType.Varchar2, 2)).Value = dt.Rows[i]["N10"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("estadoregistro", OracleDbType.Varchar2, 2)).Value = dt.Rows[i]["N11"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("totalingresossujeto", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["N12"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("totalegresossujeto", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["N13"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("fecha_carga", OracleDbType.Date)).Value = Convert.ToDateTime(fecha);
                    insertCMD.Parameters.Add(new OracleParameter("fecha_sistema", OracleDbType.Date)).Value = DateTime.Now;
                    insertCMD.Parameters.Add(new OracleParameter("secuencia_carga", OracleDbType.Decimal)).Value = Convert.ToDecimal(secuenciaCarga);
                    insertCMD.Parameters.Add(new OracleParameter("num_registro", OracleDbType.Decimal)).Value = Convert.ToDecimal(i + 1);

                    // Ejecutar INSERT
                    insertCMD.ExecuteNonQuery();
                }

                // Commit de la transacción si todo va bien
                myTrans.Commit();
                return true;
            }
            catch (Exception ex)
            {
                // Rollback en caso de error
                myTrans.Rollback();
                sError = ex.Message;
                return false;
            }
            finally
            {
                cn.Close();
            }
        }

        public Boolean CargarTC6(DataTable dt, string fecha, out string sPVError, out string sError)
        {
            Boolean r = true;
            sPVError = "";
            sError = "";
            cn.Open();
            OracleTransaction myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            try
            {
                OracleCommand getSecuenciaCMD = new OracleCommand();
                getSecuenciaCMD.Transaction = myTrans;
                getSecuenciaCMD.Connection = cn;
                // Obtener SECUENCIA_CARGA
                getSecuenciaCMD.CommandText = @"
                SELECT SECUENCIA_CARGA 
                FROM COOPCREA.TEMP_C06_TARJETAS_CREDITO 
                WHERE FECHA_CARGA = :fecha_carga AND ROWNUM = 1";
                getSecuenciaCMD.CommandType = CommandType.Text;
                getSecuenciaCMD.Parameters.Add(new OracleParameter("fecha_carga", OracleDbType.Date)).Value = Convert.ToDateTime(fecha);

                object secuenciaCargaObj = getSecuenciaCMD.ExecuteScalar();
                if (secuenciaCargaObj == null)
                {
                    sPVError = "No se encontró SECUENCIA_CARGA para la fecha proporcionada";
                    return false;
                }
                decimal secuenciaCarga = Convert.ToDecimal(secuenciaCargaObj);

                OracleCommand deleteCMD = new OracleCommand();
                deleteCMD.Transaction = myTrans;
                deleteCMD.Connection = cn;

                // Comando DELETE
                deleteCMD.CommandText = "DELETE FROM COOPCREA.TEMP_C06_TARJETAS_CREDITO WHERE FECHA_CARGA = :fecha_carga ";
                deleteCMD.CommandType = CommandType.Text;
                deleteCMD.Parameters.Add(new OracleParameter("fecha_carga", OracleDbType.Date)).Value = Convert.ToDateTime(fecha);

                // Ejecutar DELETE
                deleteCMD.ExecuteNonQuery();

                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    OracleCommand insertCMD = new OracleCommand();
                    insertCMD.Transaction = myTrans;
                    insertCMD.Connection = cn;


                    // Comando INSERT
                    insertCMD.CommandText = @"
                    INSERT INTO COOPCREA.TEMP_C06_TARJETAS_CREDITO 
                    (TIPOIDENTIFICACIONSUJETO, IDENTIFICACIONSUJETO, NUMEROTARJETA, CUPOTARJETA, CAPITALCONSUMO, TASAEFECTIVAANUAL, ESTADOOPERACION, FORMAPAGO, CAPITALVENCER1_30, CAPITALVENCER31_90, CAPITALVENCER91_180, CAPITALVENCER181_360, CAPITALVENCERMAS360, COSTOOPERATIVOVENCER, VALORNODEVINTERESES1_30, VALORNODEVINTERESES31_90, VALORNODEVINTERESES91_180, VALORNODEVINTERESES181_360, VALORNODEVINTERESESMAS360, CAPITALVENCIDO1_30, CAPITALVENCIDO31_90, CAPITALVENCIDO91_180, CAPITALVENCIDO181_360, CAPITALVENCIDOMAS360, CAPITALVENCIDO181_270, CAPITALVENCIDOMAS270, SALDOTOTAL, FORMACANCELACION, INTERESVENCIDO1_30, INTERESVENCIDO31_60, INTERESVENCIDO61_90, INTERESVENCIDO91_180, INTERESVENCIDO181_270, INTERESVENCIDOMAS270, TOTALCOSTOOPERVENCIDOS, INTERESSOBREMORA, VALORDEMANDAJUDICIAL, CARTERACASTIGADA, ORIGENOPERACION, TIPOOPERACION, FECHA_CARGA, FECHA_SISTEMA, SECUENCIA_CARGA, NUM_REGISTRO)
                    VALUES 
                    (:tipoidentificacionsujeto, :identificacionsujeto, :numerotarjeta, :cupotarjeta, :capitalconsumo, :tasaefectivaanual, :estadooperacion, :formapago, :capitalvencer1_30, :capitalvencer31_90, :capitalvencer91_180, :capitalvencer181_360, :capitalvencermas360, :costooperativovencer, :valornodevintereses1_30, :valornodevintereses31_90, :valornodevintereses91_180, :valornodevintereses181_360, :valornodevinteresesmas360, :capitalvencido1_30, :capitalvencido31_90, :capitalvencido91_180, :capitalvencido181_360, :capitalvencidomas360, :capitalvencido181_270, :capitalvencidomas270, :saldototal, :formacancelacion, :interesvencido1_30, :interesvencido31_60, :interesvencido61_90, :interesvencido91_180, :interesvencido181_270, :interesvencidomas270, :totalcostoopervencidos, :interessobremora, :valordemandajudicial, :carteracastigada, :origenoperacion, :tipooperacion, :fecha_carga, :fecha_sistema, :secuencia_carga, :num_registro)";
                    insertCMD.CommandType = CommandType.Text;
                    insertCMD.Parameters.Add(new OracleParameter("tipoidentificacionsujeto", OracleDbType.Varchar2, 1)).Value = dt.Rows[i]["N1"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("identificacionsujeto", OracleDbType.Varchar2, 15)).Value = dt.Rows[i]["N2"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("numerotarjeta", OracleDbType.Varchar2, 30)).Value = dt.Rows[i]["N3"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("cupotarjeta", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N4"]);
                    insertCMD.Parameters.Add(new OracleParameter("capitalconsumo", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N5"]);
                    insertCMD.Parameters.Add(new OracleParameter("tasaefectivaanual", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N6"]);
                    insertCMD.Parameters.Add(new OracleParameter("estadooperacion", OracleDbType.Varchar2, 3)).Value = dt.Rows[i]["N7"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("formapago", OracleDbType.Varchar2, 8)).Value = dt.Rows[i]["N8"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("capitalvencer1_30", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N9"]);
                    insertCMD.Parameters.Add(new OracleParameter("capitalvencer31_90", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N10"]);
                    insertCMD.Parameters.Add(new OracleParameter("capitalvencer91_180", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N11"]);
                    insertCMD.Parameters.Add(new OracleParameter("capitalvencer181_360", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N12"]);
                    insertCMD.Parameters.Add(new OracleParameter("capitalvencermas360", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N13"]);
                    insertCMD.Parameters.Add(new OracleParameter("costooperativovencer", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N14"]);
                    insertCMD.Parameters.Add(new OracleParameter("valornodevintereses1_30", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N15"]);
                    insertCMD.Parameters.Add(new OracleParameter("valornodevintereses31_90", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N16"]);
                    insertCMD.Parameters.Add(new OracleParameter("valornodevintereses91_180", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N17"]);
                    insertCMD.Parameters.Add(new OracleParameter("valornodevintereses181_360", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N18"]);
                    insertCMD.Parameters.Add(new OracleParameter("valornodevinteresesmas360", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N19"]);
                    insertCMD.Parameters.Add(new OracleParameter("capitalvencido1_30", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N20"]);
                    insertCMD.Parameters.Add(new OracleParameter("capitalvencido31_90", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N21"]);
                    insertCMD.Parameters.Add(new OracleParameter("capitalvencido91_180", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N22"]);
                    insertCMD.Parameters.Add(new OracleParameter("capitalvencido181_360", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N23"]);
                    insertCMD.Parameters.Add(new OracleParameter("capitalvencidomas360", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N24"]);
                    insertCMD.Parameters.Add(new OracleParameter("capitalvencido181_270", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N25"]);
                    insertCMD.Parameters.Add(new OracleParameter("capitalvencidomas270", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N26"]);
                    insertCMD.Parameters.Add(new OracleParameter("saldototal", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N27"]);
                    insertCMD.Parameters.Add(new OracleParameter("formacancelacion", OracleDbType.Varchar2, 2)).Value = dt.Rows[i]["N28"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("interesvencido1_30", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N29"]);
                    insertCMD.Parameters.Add(new OracleParameter("interesvencido31_60", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N30"]);
                    insertCMD.Parameters.Add(new OracleParameter("interesvencido61_90", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N31"]);
                    insertCMD.Parameters.Add(new OracleParameter("interesvencido91_180", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N32"]);
                    insertCMD.Parameters.Add(new OracleParameter("interesvencido181_270", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N33"]);
                    insertCMD.Parameters.Add(new OracleParameter("interesvencidomas270", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N34"]);
                    insertCMD.Parameters.Add(new OracleParameter("totalcostoopervencidos", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N35"]);
                    insertCMD.Parameters.Add(new OracleParameter("interessobremora", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N36"]);
                    insertCMD.Parameters.Add(new OracleParameter("valordemandajudicial", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N37"]);
                    insertCMD.Parameters.Add(new OracleParameter("carteracastigada", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N38"]);
                    insertCMD.Parameters.Add(new OracleParameter("origenoperacion", OracleDbType.Varchar2, 2)).Value = dt.Rows[i]["N39"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("tipooperacion", OracleDbType.Varchar2, 8)).Value = dt.Rows[i]["N40"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("fecha_carga", OracleDbType.Date)).Value = Convert.ToDateTime(fecha);
                    insertCMD.Parameters.Add(new OracleParameter("fecha_sistema", OracleDbType.Date)).Value = DateTime.Now;
                    insertCMD.Parameters.Add(new OracleParameter("secuencia_carga", OracleDbType.Decimal)).Value = Convert.ToDecimal(secuenciaCarga);
                    insertCMD.Parameters.Add(new OracleParameter("num_registro", OracleDbType.Decimal)).Value = Convert.ToDecimal(i + 1);

                    // Ejecutar INSERT
                    insertCMD.ExecuteNonQuery();
                }

                // Commit de la transacción si todo va bien
                myTrans.Commit();
                return true;
            }
            catch (Exception ex)
            {
                // Rollback en caso de error
                myTrans.Rollback();
                sError = ex.Message;
                return false;
            }
            finally
            {
                cn.Close();
            }
        }

        public Boolean CargarTC7(DataTable dt, string fecha, out string sPVError, out string sError)
        {
            Boolean r = true;
            sPVError = "";
            sError = "";
            cn.Open();
            OracleTransaction myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            try
            {
                OracleCommand getSecuenciaCMD = new OracleCommand();
                getSecuenciaCMD.Transaction = myTrans;
                getSecuenciaCMD.Connection = cn;
                // Obtener SECUENCIA_CARGA
                getSecuenciaCMD.CommandText = @"
                SELECT SECUENCIA_CARGA 
                FROM COOPCREA.temp_c07_tarjetas_credito 
                WHERE FECHA_CARGA = :fecha_carga AND ROWNUM = 1";
                getSecuenciaCMD.CommandType = CommandType.Text;
                getSecuenciaCMD.Parameters.Add(new OracleParameter("fecha_carga", OracleDbType.Date)).Value = Convert.ToDateTime(fecha);

                object secuenciaCargaObj = getSecuenciaCMD.ExecuteScalar();
                if (secuenciaCargaObj == null)
                {
                    sPVError = "No se encontró SECUENCIA_CARGA para la fecha proporcionada";
                    return false;
                }
                decimal secuenciaCarga = Convert.ToDecimal(secuenciaCargaObj);

                OracleCommand deleteCMD = new OracleCommand();
                deleteCMD.Transaction = myTrans;
                deleteCMD.Connection = cn;

                // Comando DELETE
                deleteCMD.CommandText = "DELETE FROM COOPCREA.temp_c07_tarjetas_credito WHERE FECHA_CARGA = :fecha_carga ";
                deleteCMD.CommandType = CommandType.Text;
                deleteCMD.Parameters.Add(new OracleParameter("fecha_carga", OracleDbType.Date)).Value = Convert.ToDateTime(fecha);

                // Ejecutar DELETE
                deleteCMD.ExecuteNonQuery();

                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    OracleCommand insertCMD = new OracleCommand();
                    insertCMD.Transaction = myTrans;
                    insertCMD.Connection = cn;


                    // Comando INSERT
                    insertCMD.CommandText = @"
                    INSERT INTO COOPCREA.temp_c07_tarjetas_credito 
                    (TIPOIDENTIFICACIONSUJETO, IDENTIFICACIONSUJETO, NUMEROTARJETA, DIASMOROSIDAD, CALIFICACION, CALIFICACIONHOMOLOGADA, PROVISIONESPECIFICA, PROVISIONCONSTITUIDA, VALORMINIMOPAGAR, VALORPAGADO, FECHA_CARGA, FECHA_SISTEMA, SECUENCIA_CARGA, NUM_REGISTRO, CAPITALPORPAGAR)
                    VALUES 
                    (:tipoidentificacionsujeto, :identificacionsujeto, :numerotarjeta, :diasmorosidad, :calificacion, :calificacionhomologada, :provisionespecifica, :provisionconstituida, :valorminimopagar, :valorpagado, :fecha_carga, :fecha_sistema, :secuencia_carga, :num_registro, :capitalporpagar)";
                    insertCMD.Parameters.Add(new OracleParameter("tipoidentificacionsujeto", OracleDbType.Varchar2, 2)).Value = dt.Rows[i]["N1"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("identificacionsujeto", OracleDbType.Varchar2, 15)).Value = dt.Rows[i]["N2"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("numerotarjeta", OracleDbType.Varchar2, 40)).Value = dt.Rows[i]["N3"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("diasmorosidad", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["N4"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("calificacion", OracleDbType.Varchar2, 4)).Value = dt.Rows[i]["N5"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("calificacionhomologada", OracleDbType.Varchar2, 4)).Value = dt.Rows[i]["N6"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("provisionespecifica", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["N7"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("provisionconstituida", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["N8"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("valorminimopagar", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["N9"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("valorpagado", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["N10"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("fecha_carga", OracleDbType.Date)).Value = Convert.ToDateTime(fecha);
                    insertCMD.Parameters.Add(new OracleParameter("fecha_sistema", OracleDbType.Date)).Value = DateTime.Now;
                    insertCMD.Parameters.Add(new OracleParameter("secuencia_carga", OracleDbType.Decimal)).Value = Convert.ToDecimal(secuenciaCarga);
                    insertCMD.Parameters.Add(new OracleParameter("num_registro", OracleDbType.Decimal)).Value = Convert.ToDecimal(i + 1);
                    insertCMD.Parameters.Add(new OracleParameter("capitalporpagar", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["N11"].ToString());

                    // Ejecutar INSERT
                    insertCMD.ExecuteNonQuery();
                }

                // Commit de la transacción si todo va bien
                myTrans.Commit();
                return true;
            }
            catch (Exception ex)
            {
                // Rollback en caso de error
                myTrans.Rollback();
                sError = ex.Message;
                return false;
            }
            finally
            {
                cn.Close();
            }
        }

        public DataSet CargarDatos_WAPV2(string sFecha_Inicial, string sFecha_Final, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("UAFE_REPORTE_V_2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Inicial));//new OracleDate(Convert.ToDateTime(sFecha_Inicial).ToString("dd/MM/yyyy"));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Final));//new OracleDate(Convert.ToDateTime(sFecha_Final).ToString("dd/MM/yyyy"));

            //DataSet dt = DevolverDataSet(myCMD, out sError);

            //return dt;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.Varchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().Equals("null") ? "" : paramter1.Value.ToString();
            return dt;
        }

        public DataSet ReporteInformacionRecaudacionPublica(string sFechaIni, string sFechaFin, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANCO_CENTRAL.P_REP_BC_RECAUDACION_PUBLICA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_FechaIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ReporteProductosFinancierosv2(string sFechaIni, string sFechaFin, string sestado, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANCO_CENTRAL.P_REP_BC_PROD_FINAN_V2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pr_Fechaini", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pr_FechaFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_estado", OracleDbType.NVarchar2, 200)).Value = sestado;//auto

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;

        }

        public DataSet CargarDatos_TASAINTERESV2(string sFecha_Inicial, string sFecha_Final, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANCO_CENTRAL.P_REP_BC_TASA_INTERES_V2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PR_FECHAINI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Inicial));
            myCMD.Parameters.Add(new OracleParameter("PR_FECHAFIN", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Final));

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.Varchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().Equals("null") ? "" : paramter1.Value.ToString();
            return dt;
        }

        //****03/07/2019**
        //****GeneradorReporetes/ReporteActualizaDatOperacionesCartera
        public DataSet EstructuraC01A(string sCodigoEmpresa, string sFecha_Inicial, string sFecha_Final, string sNumeroTramite, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SEPS.P_C01_A", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha_Inicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha_Final).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_nro_tramite", OracleDbType.NVarchar2)).Value = sNumeroTramite;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.Varchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().Equals("null") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public DataSet ReporteEstructuraDatos_V3(string sFechaIni, string sFechaFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SEPS.P_D01_V_3", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy"))); ;

            OracleParameter parameter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter.Value.ToString().Equals("null") ? "" : parameter.Value.ToString();

            return dt;
        }

        //---13/11/2019
        //---GeneradorReportes/ReporteBCEProductosFinancieros.aspx
        public DataSet ReporteEstructuraBCE01(string sFechaIni, string sFechaFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANCO_CENTRAL.P_BCE01", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy"))); ;

            OracleParameter parameter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter.Value.ToString().Equals("null") ? "" : parameter.Value.ToString();

            return dt;
        }

        //---13/11/2019
        //---GeneradorReportes/ReporteBCEProductosFinancieros.aspx
        public DataSet ReporteEstructuraBCE02(string sFechaIni, string sFechaFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANCO_CENTRAL.P_BCE02", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy"))); ;

            OracleParameter parameter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter.Value.ToString().Equals("null") ? "" : parameter.Value.ToString();

            return dt;
        }

        public DataSet ReporteAltaDenominacion(string sFechaIni, string sFechaFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANCO_CENTRAL.P_ALTA_DENOMINACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_FechaIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));

            OracleParameter parameter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter.Value.ToString().Equals("null") ? "" : parameter.Value.ToString();

            return dt;
        }

        public DataSet CargarDatos_Balances_b13(string sCuentaIni, string sCuentaFinal, string sFechaIni, string sFechaFin, string sNivel, string sPeriodo,
                                         string sCodEmpresa, string sCodSucursal, string sCodUsuario, string sMaquina, out string sPv_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REPORTES_SEPS.P_B13", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("(Pv_Cuenta_Inicial", OracleDbType.NVarchar2, 200)).Value = sCuentaIni;
            myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Final", OracleDbType.NVarchar2, 200)).Value = sCuentaFinal;
            myCMD.Parameters.Add(new OracleParameter("Pv_FechaInicial ", OracleDbType.NVarchar2, 200)).Value = sFechaIni;
            myCMD.Parameters.Add(new OracleParameter("Pv_FechaFinal", OracleDbType.NVarchar2, 200)).Value = sFechaFin;
            myCMD.Parameters.Add(new OracleParameter("Pn_Nivel", OracleDbType.Decimal)).Value = sNivel;
            myCMD.Parameters.Add(new OracleParameter("Pn_Periodo", OracleDbType.Decimal)).Value = sPeriodo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Empresa", OracleDbType.NVarchar2, 200)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_CodigoSucursal", OracleDbType.NVarchar2, 200)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_maquina", OracleDbType.NVarchar2, 200)).Value = sMaquina;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.Varchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPv_Error = paramter1.Value.ToString().Equals("null") ? "" : paramter1.Value.ToString();
            return dt;

        }

        public DataSet ReportefCRS(string sFechaIni, string sFechaFin, string tipoMensaje, string sCodUsuario, out string sPvMensaje, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SRI.P_CRS701", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_FechaIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_tipoMensaje", OracleDbType.NVarchar2)).Value = tipoMensaje;
            myCMD.Parameters.Add(new OracleParameter("Pn_Usuario", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter parameter0 = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 2000);
            parameter0.Direction = ParameterDirection.Output;

            OracleParameter parameter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            parameter.Direction = ParameterDirection.Output;



            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvMensaje = parameter0.Value.ToString().Equals("null") ? "" : parameter0.Value.ToString();
            sPvError = parameter.Value.ToString().Equals("null") ? "" : parameter.Value.ToString();

            return dt;
        }

        public DataSet CargarDatos_RFD(string sFecha_Inicial, string sFecha_Final, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_RED_FINAN_DESA.P_ESTRUCTURA_CLIENTE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Inicial));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Final));

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.Varchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().Equals("null") ? "" : paramter1.Value.ToString();
            return dt;
        }

        public DataSet CargarDatos_TASAINTERESV3(string sFecha_Inicial, string sFecha_Final, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANCO_CENTRAL.P_REP_BC_TASA_INTERES_V3", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PR_FECHAINI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Inicial));
            myCMD.Parameters.Add(new OracleParameter("PR_FECHAFIN", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Final));

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.Varchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().Equals("null") ? "" : paramter1.Value.ToString();
            return dt;
        }

        public DataSet ReporteSepsC05(string sCodEmpresa, string sFechaIni, string sFechaFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SEPS.P_C05", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy"))); ;

            OracleParameter parameter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter.Value.ToString().Equals("null") ? "" : parameter.Value.ToString();

            return dt;
        }

        public DataSet ReporteSepsC06(string sCodEmpresa, string sFechaIni, string sFechaFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SEPS.P_C06", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy"))); ;

            OracleParameter parameter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter.Value.ToString().Equals("null") ? "" : parameter.Value.ToString();

            return dt;
        }

        public DataSet ReporteSepsC07(string sCodEmpresa, string sFechaIni, string sFechaFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SEPS.P_C07", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));

            OracleParameter parameter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter.Value.ToString().Equals("null") ? "" : parameter.Value.ToString();

            return dt;
        }

        public Boolean generarDataQuejasEstructura(string sFechaIni, string sFechaFin, out string sPVError, out string sError)
        {
            Boolean r = false;
            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            myCMD.CommandText = "PK_ESTRUCTURA_SEPS.P_EST_QUEJAS";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));
            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPVError = parameter1.Value.ToString().Equals("null") ? "" : parameter1.Value.ToString();
            if (!r && !sPVError.Trim().ToUpper().Equals("NULL"))
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }
        public Boolean CargarIndicadoresGenero(DataTable dt, string sCodUsuario, out string sPVError, out string sError)
        {
            Boolean r = true;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sPVError = "";
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {


                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                string num_cre = dt.Rows[i]["N1"].ToString();


                if (dt.Rows[i]["N1"].ToString().Length < 1 || dt.Rows[i]["N2"].ToString().Length < 1 || dt.Rows[i]["N5"].ToString().Length < 1 || dt.Rows[i]["N6"].ToString().Length < 1 || dt.Rows[i]["N7"].ToString().Length < 1 || dt.Rows[i]["N8"].ToString().Length < 1)
                {
                    sPVError = "ERROR EN DATOS, EXISTE CAMPO VACIO";
                    return r;
                }
                else
                {

                    myCMD.CommandText = "PK_ESTRUCTURA_SEPS.P_CARGAR_MASIVA_IG01";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_secuencia", OracleDbType.Decimal)).Value = i;
                    myCMD.Parameters.Add(new OracleParameter("Pv_CodigoIndicador", OracleDbType.NVarchar2, 5000)).Value = dt.Rows[i]["N2"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_valor_indicador_hombre", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N5"].ToString());
                    myCMD.Parameters.Add(new OracleParameter("Pn_valor_indicador_mujer", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N6"].ToString());
                    myCMD.Parameters.Add(new OracleParameter("Pn_valor_indicador_juridico", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N7"].ToString());
                    myCMD.Parameters.Add(new OracleParameter("Pn_valor_indicador_total", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N8"].ToString());
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
                    myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = Convert.ToDateTime(dt.Rows[i]["N9"].ToString());
                    OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 500);
                    paramter1.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPVError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);
                    if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        public DataSet ReporteSepsIG01(string sCodEmpresa, string sFechaIni, string sFechaFin, string sHistorico, out string sMensaje, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SEPS.P_IG01", cn);
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_Genera_historico", OracleDbType.NVarchar2, 200)).Value = sHistorico;//1
            OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;
            OracleParameter parameter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);


            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            sPvError = parameter.Value.ToString().Equals("null") ? "" : parameter.Value.ToString();

            return dt;
        }

        //****16/08/2023**
        //****GeneradorReporetes/ReporteSEPSC60.aspx
        public DataSet EstructuraC60(string sCodigoEmpresa, string sFecha_Inicial, string sFecha_Final, string sNumeroTramite, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SEPS.P_C60", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha_Inicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha_Final).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_nro_tramite", OracleDbType.NVarchar2)).Value = sNumeroTramite;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.Varchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().Equals("null") ? "" : paramter1.Value.ToString();

            return dt;
        }


        public DataSet AnexoRotef(string sFechaIni, string sFechaFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SRI.P_ROTEF_V2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_FechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy"))); ;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy"))); ;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.Varchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().Equals("null") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public Boolean ReporteRebefics(string sFechaIni, string sFechaFin, string codigoUsuario, out string sPv_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTRUCTURA_SRI.P_REBEFIS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("Pd_fechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoUsuario", OracleDbType.Decimal)).Value = codigoUsuario;

            OracleParameter parameter0 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter0.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sPv_Error = parameter0.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter0.Value.ToString();
            return r;
        }

    }
}
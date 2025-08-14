using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Types;

namespace CapaDeDatosContabilidad
{
    public class clsReportes : clsConectar
    {
        public clsReportes(objGeneral obj)
            : base(obj)
        { }
        public clsReportes(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public DataSet CargarDatosBGBR(string sMes, string sCuentaInicial, string sCuentaFinal, string sFechaInicial, string sFechaFinal,
                                        string sNivel, string sCodigoPer, string sCodigoEmp, string sCodigoSuc, string sCodigoUsuario,
                                        string sMaquina, string sComCierre, string sBGoER, string sCeros, string sGrMo,
                                        out string sNumNivel, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.P_GENERA_BALANCE", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pv_mes", OracleDbType.NVarchar2)).Value = sMes;
            comando.Parameters.Add(new OracleParameter("Pv_Cuenta_Inicial", OracleDbType.NVarchar2)).Value = sCuentaInicial;
            comando.Parameters.Add(new OracleParameter("Pv_Cuenta_Final", OracleDbType.NVarchar2)).Value = sCuentaFinal;
            comando.Parameters.Add(new OracleParameter("Pv_FechaInicial", OracleDbType.NVarchar2)).Value = sFechaInicial;
            comando.Parameters.Add(new OracleParameter("Pv_FechaFinal", OracleDbType.NVarchar2)).Value = sFechaFinal;
            comando.Parameters.Add(new OracleParameter("Pn_Nivel", OracleDbType.Decimal)).Value = sNivel;
            comando.Parameters.Add(new OracleParameter("Pn_Periodo", OracleDbType.Decimal)).Value = sCodigoPer;
            comando.Parameters.Add(new OracleParameter("Pv_Empresa", OracleDbType.NVarchar2)).Value = sCodigoEmp;
            comando.Parameters.Add(new OracleParameter("Pv_CodigoSucursal", OracleDbType.NVarchar2)).Value = sCodigoSuc;
            comando.Parameters.Add(new OracleParameter("Pn_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            comando.Parameters.Add(new OracleParameter("Pv_maquina", OracleDbType.NVarchar2)).Value = sMaquina;
            comando.Parameters.Add(new OracleParameter("Pb_Considera_Comp_Cierre", OracleDbType.Decimal)).Value = sComCierre;
            comando.Parameters.Add(new OracleParameter("Pv_BGoER", OracleDbType.NVarchar2)).Value = sBGoER;
            comando.Parameters.Add(new OracleParameter("Pv_Grupo_Mov", OracleDbType.NVarchar2)).Value = sGrMo;
            comando.Parameters.Add(new OracleParameter("Pv_Ceros", OracleDbType.NVarchar2)).Value = sCeros;
            OracleParameter paramter = comando.Parameters.Add("numeronivel", OracleDbType.Decimal);
            paramter.Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_BALANCE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(comando, out sError);
            sNumNivel = paramter.Value.ToString();
            return dt;
        }

        public DataSet CargarDatosCTAIF(string sCodigoPer, string sCodigoEmp, string sCodigoSuc, out string sNomInicio, out string sNomFinal, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.lstDevolverCTAInicioFinal", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPer;
            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmp;
            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSuc;
            OracleParameter paramter = comando.Parameters.Add("nombreinicio", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = comando.Parameters.Add("nombrefinal", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_VALORES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(comando, out sError);
            sNomInicio = paramter.Value.ToString();
            sNomFinal = paramter1.Value.ToString();
            return dt;
        }

        public DataSet CargarDatosDiarioGeneral(string sCodigoPer, string sCodigoEmp, string sCodigoSuc, string sDocInicio, string sDocFinal,
                                            string sFechaInicial, string sFechaFinal, string sEstado, out string sTGD, out string sTGC,
                                            out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.P_DIARIO_GENERAL", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pn_docini", OracleDbType.Decimal)).Value = sDocInicio;
            comando.Parameters.Add(new OracleParameter("Pn_docfin", OracleDbType.Decimal)).Value = sDocFinal;
            comando.Parameters.Add(new OracleParameter("Pn_periodo", OracleDbType.Decimal)).Value = sCodigoPer;
            comando.Parameters.Add(new OracleParameter("Pd_fini", OracleDbType.Date)).Value = Convert.ToDateTime(sFechaInicial);
            comando.Parameters.Add(new OracleParameter("Pd_ffin", OracleDbType.Date)).Value = Convert.ToDateTime(sFechaFinal);
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmp;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSuc;
            comando.Parameters.Add(new OracleParameter("Pv_Estado", OracleDbType.NVarchar2)).Value = sEstado;
            OracleParameter paramter = comando.Parameters.Add("totalgd", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = comando.Parameters.Add("totalgc", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_DIARIO_GENERALC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_DIARIO_GENERALD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(comando, out sError);
            sTGD = paramter.Value.ToString();
            sTGC = paramter1.Value.ToString();
            return dt;
        }

        public DataSet CargarDatosEstadoCuenta(string sCodigoEmp, string sCodigoSuc, string sCodigoUsuario, string sCtaInicio, string sCtaFinal,
                                            string sEstado, string sFechaInicial, string sFechaFinal, string sCodigoPer, string sConsolida, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.P_ESTADO_CUENTA", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.NVarchar2)).Value = sCodigoEmp;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.NVarchar2)).Value = sCodigoSuc;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.NVarchar2)).Value = sCodigoUsuario;
            comando.Parameters.Add(new OracleParameter("Pv_Cuenta_ini", OracleDbType.NVarchar2)).Value = sCtaInicio;
            comando.Parameters.Add(new OracleParameter("Pv_Cuenta_fin", OracleDbType.NVarchar2)).Value = sCtaFinal;
            comando.Parameters.Add(new OracleParameter("Pv_Estado", OracleDbType.NVarchar2)).Value = sEstado;
            comando.Parameters.Add(new OracleParameter("Pd_FecInicial", OracleDbType.Date)).Value = Convert.ToDateTime(sFechaInicial);
            comando.Parameters.Add(new OracleParameter("Pd_FecFinal", OracleDbType.Date)).Value = Convert.ToDateTime(sFechaFinal);
            comando.Parameters.Add(new OracleParameter("Pn_PerCodigo", OracleDbType.Decimal)).Value = sCodigoPer;
            comando.Parameters.Add(new OracleParameter("Pv_Consolida", OracleDbType.NVarchar2)).Value = sConsolida;
            comando.Parameters.Add("C_CTA_SALDO_ANTERIOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_CTA_DET_CUENTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargarDatosBalaceComprobacion(string sCuentaInicial, string sCuentaFinal, string sFechaInicial, string sFechaFinal,
                                                    string sNivel, string sCodigoPer, string sCodigoEmp, string sCodigoSuc, string sCodigoUsuario,
                                                    string sMaquina, string sGrMo, string sCeros, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.P_BALANCE_COMPROB", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pv_Cuenta_Inicial", OracleDbType.NVarchar2)).Value = sCuentaInicial;
            comando.Parameters.Add(new OracleParameter("Pv_Cuenta_Final", OracleDbType.NVarchar2)).Value = sCuentaFinal;
            comando.Parameters.Add(new OracleParameter("Pv_FechaInicial", OracleDbType.NVarchar2)).Value = sFechaInicial;
            comando.Parameters.Add(new OracleParameter("Pv_FechaFinal", OracleDbType.NVarchar2)).Value = sFechaFinal;
            comando.Parameters.Add(new OracleParameter("Pn_Nivel", OracleDbType.Decimal)).Value = sNivel;
            comando.Parameters.Add(new OracleParameter("Pn_Periodo", OracleDbType.Decimal)).Value = sCodigoPer;
            comando.Parameters.Add(new OracleParameter("Pv_Empresa", OracleDbType.NVarchar2)).Value = sCodigoEmp;
            comando.Parameters.Add(new OracleParameter("Pv_CodigoSucursal", OracleDbType.NVarchar2)).Value = sCodigoSuc;
            comando.Parameters.Add(new OracleParameter("Pn_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            comando.Parameters.Add(new OracleParameter("Pv_maquina", OracleDbType.NVarchar2)).Value = sMaquina;
            comando.Parameters.Add(new OracleParameter("Pv_Grupo_Mov", OracleDbType.NVarchar2)).Value = sGrMo;
            comando.Parameters.Add(new OracleParameter("Pv_Ceros", OracleDbType.NVarchar2)).Value = sCeros;
            comando.Parameters.Add("C_BALANCE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_SUMAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(comando, out sError);
            return dt;
        }

        //11/09/2015
        //Contabilidad/ContaReporteRML.aspx
        public DataSet ReporteRML(string sFechaInicial,string sFechaFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_RML", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_FecIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFechaInicial));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFechaFinal));

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            
            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }
    }
}

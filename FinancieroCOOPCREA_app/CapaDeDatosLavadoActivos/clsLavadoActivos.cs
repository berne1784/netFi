using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Types;
using Oracle.DataAccess.Client;
using System.Data;

namespace CapaDeDatosLavadoActivos
{
    public class clsLavadoActivos : clsConectar
    {
        public clsLavadoActivos(objGeneral obj) : base(obj) { }


        //**24/08/2018
        //*******************LavadoActivos/MantenimientoFactor.aspx
        public Boolean GrabarFactor(string sAccion,string sCodigoUsuario, string sInputCodigo, string sNombre, string sPorcentaje,
                                    out string sOutPutCodigo, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_MANT_FACTOR", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 20)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            OracleParameter paramterCodigo = myCMD.Parameters.Add("Pn_codigo", OracleDbType.Decimal);
            paramterCodigo.Direction = ParameterDirection.InputOutput;
            paramterCodigo.Value = new OracleDecimal(Decimal.TryParse(sInputCodigo, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("Pv_Nombre", OracleDbType.NVarchar2, 200)).Value = sNombre;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porc_Pondera", OracleDbType.Decimal)).Value = sPorcentaje;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutPutCodigo = paramterCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigo.Value.ToString();

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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

        //**24/08/2018
        //*******************LavadoActivos/MantenimientoFactor.aspx
        public DataSet ListaFactor(string sTipoConsulta, string sFiltro, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_CONSULTA_FACTOR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_consulta", OracleDbType.NVarchar2, 200)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //**24/08/2018
        //*******************LavadoActivos/MantenimientoNivelRiesgo.aspx
        public Boolean GrabarNivelRiesgo(string sAccion, string sInputCodigo, string sDescripcion, string sNivelRiesgoIni, string sNivelRiesgoFin,
                                         out string sOutPutCodigo, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_MANT_NIVEL_RIESGO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 20)).Value = sAccion;

            OracleParameter paramterCodigo = myCMD.Parameters.Add("Pn_codigo", OracleDbType.Decimal);
            paramterCodigo.Direction = ParameterDirection.InputOutput;
            paramterCodigo.Value = new OracleDecimal(Decimal.TryParse(sInputCodigo, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("Pv_descripcion", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pn_NivRiIni", OracleDbType.Decimal)).Value = sNivelRiesgoIni;
            myCMD.Parameters.Add(new OracleParameter("Pn_NivRiFin", OracleDbType.Decimal)).Value = sNivelRiesgoFin;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutPutCodigo = paramterCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigo.Value.ToString();

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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


        //**24/08/2018
        //*******************LavadoActivos/MantenimientoNivelRiesgo.aspx
        public DataSet ListaNivelRiesgo(string sTipoConsulta, string sFiltro, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_CONSULTA_NIVEL_RIESGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_consulta", OracleDbType.NVarchar2, 200)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //**27/08/2018
        //*******************LavadoActivos/MantenimientoCriterios.aspx
        public Boolean GrabarCriterios(string sAccion, string sCodigoUsuario, string sInputCodigo, string sNombre, string sPorcentaje,
                                       out string sOutPutCodigo, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_MANT_CRITERIOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 20)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterCodigo = myCMD.Parameters.Add("Pn_codigo", OracleDbType.Decimal);
            paramterCodigo.Direction = ParameterDirection.InputOutput;
            paramterCodigo.Value = new OracleDecimal(Decimal.TryParse(sInputCodigo, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("Pv_Nombre", OracleDbType.NVarchar2, 200)).Value = sNombre;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porcentaje", OracleDbType.Decimal)).Value = sPorcentaje;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutPutCodigo = paramterCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigo.Value.ToString();

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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

        //**27/08/2018
        //*******************LavadoActivos/MantenimientoCriterios.aspx
        public DataSet ListaCriterios(string sTipoConsulta, string sFiltro, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_CONSULTA_CRITERIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_consulta", OracleDbType.NVarchar2, 200)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //**27/08/2018
        //*******************LavadoActivos/MantenimientoFactorCriterio.aspx
        public DataSet ListaFactorCriterio(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_CURSORES_FACTOR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_FACTOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CRITERIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //**27/08/2018
        //*******************LavadoActivos/MantenimientoFactorCriterio.aspx
        public DataSet DatosFactorCriterio(string sCodigoFactor, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_CURSORES_FACTOR_CRITERIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoFactor", OracleDbType.Decimal)).Value = sCodigoFactor;

            myCMD.Parameters.Add("C_FACTOR_CRITERIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //**27/08/2018
        //*******************LavadoActivos/MantenimientoFactorCriterio.aspx
        public Boolean GrabarFactorCriterio(string sAccion, string sCodigoUsuario, string sCodigoFactor, string sCodigoCriterio, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_MANT_FACTOR_CRITERIO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 20)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoFactor", OracleDbType.NVarchar2, 200)).Value = sCodigoFactor;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoCriterio", OracleDbType.Decimal)).Value = sCodigoCriterio;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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

        //**27/08/2018
        //*******************LavadoActivos/MantenimientoFactorCriterio.aspx
        public DataSet ConsultaFactorCriterio(string sTipoConsulta, string sFiltro, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_CONSULTA_FACTOR_CRITERIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_consulta", OracleDbType.NVarchar2, 200)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


        //**27/08/2018
        //*******************LavadoActivos/MantenimientoCriterioCaracter.aspx
        public DataSet ConsultaCriterio(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_CURSOR_CRITERIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //**27/08/2018
        //*******************LavadoActivos/MantenimientoCriterioCaracter.aspx
        public Boolean GuardarCriterioCaracter(string sAccion,string sCodigoUsuario, string sBandera, DataTable dt, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            sPVError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_PREVENCION_LAVADO.P_MANT_CRITERIO_CARACTER";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 20)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigoCriterio", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_CRITERIO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_DescripcionCaracter", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["CARACTERISTICA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_NivelRiesgo", OracleDbType.Decimal)).Value = dt.Rows[i]["NIVEL_RIESGO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_CodigoProd_ActEcon", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["CODIGO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_RangoIni", OracleDbType.Decimal)).Value = dt.Rows[i]["RANGO_INI"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_RangoFin", OracleDbType.Decimal)).Value = dt.Rows[i]["RANGO_FIN"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Ln_Bandera", OracleDbType.Decimal)).Value = sBandera;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }


        //**27/08/2018
        //*******************LavadoActivos/MantenimientoCriterioCaracter.aspx
        public DataSet ConsultaCriterioCaracter(string sTipoConsulta, string sFiltro, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_CONSULTA_CRITERIO_CARACTER", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_consulta", OracleDbType.NVarchar2, 200)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**28/08/2018
        //*******************LavadoActivos/MantenimientoPorceValAcumulado.aspx
        public Boolean GrabarConfPorceValAcumulado(string sAccion, string sCodigoUsuario, string sInputCodigo, string sDescripcion,
                                                   string sPorcentaje, string sNivelRiesgo, out string sOutPutCodigo, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_PROD_CONF_PORC_VALORACUM", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 20)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterCodigo = myCMD.Parameters.Add("Pn_codigo", OracleDbType.Decimal);
            paramterCodigo.Direction = ParameterDirection.InputOutput;
            paramterCodigo.Value = new OracleDecimal(Decimal.TryParse(sInputCodigo, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porcentaje", OracleDbType.Decimal)).Value = sPorcentaje;
            myCMD.Parameters.Add(new OracleParameter("Pn_NivelRiesgo", OracleDbType.Decimal)).Value = sNivelRiesgo;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutPutCodigo = paramterCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigo.Value.ToString();

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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


        //**28/08/2018
        //*******************LavadoActivos/MantenimientoCriterioCaracter.aspx
        public DataSet ConsultaConfPorceValAcumulado(string sTipoConsulta, string sFiltro, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_CONS_PROD_PORC_VALORACUM", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_consulta", OracleDbType.NVarchar2, 200)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**28/08/2018
        //*******************LavadoActivos/MantenimientoNumOpeAcu.aspx
        public Boolean GrabarConfNumOpeAcumulado(string sAccion, string sCodigoUsuario, string sInputCodigo, string sDescripcion,
                                                   string sPorcentaje, string sNivelRiesgo, out string sOutPutCodigo, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_PROD_CONF_NUMOPER_ACUM", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 20)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterCodigo = myCMD.Parameters.Add("Pn_codigo", OracleDbType.Decimal);
            paramterCodigo.Direction = ParameterDirection.InputOutput;
            paramterCodigo.Value = new OracleDecimal(Decimal.TryParse(sInputCodigo, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porcentaje", OracleDbType.Decimal)).Value = sPorcentaje;
            myCMD.Parameters.Add(new OracleParameter("Pn_NivelRiesgo", OracleDbType.Decimal)).Value = sNivelRiesgo;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutPutCodigo = paramterCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigo.Value.ToString();

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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

        //**28/08/2018
        //*******************LavadoActivos/MantenimientoNumOpeAcu.aspx
        public DataSet ConsultaConfNumOpAcumulado(string sTipoConsulta, string sFiltro, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_CONS_PROD_NUMOPER_ACUM", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_consulta", OracleDbType.NVarchar2, 200)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**28/08/2018
        //*******************LavadoActivos/MantenimientoOpracionesActivas.aspx
        public Boolean GrabarConfOperacionesActivas(string sAccion, string sCodigoUsuario, string sDiasDesde, string sDiasHasta, string sDescripcion, string sNivelRiesgo, string sInputCodigo,
                                                    out string sOutPutCodigo, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_PROD_CONF_OPER_ACTIVAS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 20)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_DiaDesde", OracleDbType.Decimal)).Value = sDiasDesde;
            myCMD.Parameters.Add(new OracleParameter("Pn_DiaHasta", OracleDbType.Decimal)).Value = sDiasHasta;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pn_NivelRiesgo", OracleDbType.Decimal)).Value = sNivelRiesgo;

            OracleParameter paramterCodigo = myCMD.Parameters.Add("Pn_codigo", OracleDbType.Decimal);
            paramterCodigo.Direction = ParameterDirection.InputOutput;
            paramterCodigo.Value = new OracleDecimal(Decimal.TryParse(sInputCodigo, out sDecimal) ? sDecimal : 0);

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutPutCodigo = paramterCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigo.Value.ToString();

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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

        //**28/08/2018
        //*******************LavadoActivos/MantenimientoOpracionesActivas.aspx
        public DataSet ConsultaConfOperacionesActivas(string sTipoConsulta, string sFiltro, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_CONS_PROD_CONF_OPER_ACTIVAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_consulta", OracleDbType.NVarchar2, 200)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**28/08/2018
        //*******************LavadoActivos/MantenimientoOpracionesPasivas.aspx
        public Boolean GrabarConfOperacionesPasivas(string sAccion, string sCodigoUsuario, string sDiasDesde, string sDiasHasta, string sDescripcion, string sNivelRiesgo, string sInputCodigo,
                                                    out string sOutPutCodigo, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_PROD_CONF_OPER_PASIVAS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 20)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_DiaDesde", OracleDbType.Decimal)).Value = sDiasDesde;
            myCMD.Parameters.Add(new OracleParameter("Pn_DiaHasta", OracleDbType.Decimal)).Value = sDiasHasta;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pn_NivelRiesgo", OracleDbType.Decimal)).Value = sNivelRiesgo;

            OracleParameter paramterCodigo = myCMD.Parameters.Add("Pn_codigo", OracleDbType.Decimal);
            paramterCodigo.Direction = ParameterDirection.InputOutput;
            paramterCodigo.Value = new OracleDecimal(Decimal.TryParse(sInputCodigo, out sDecimal) ? sDecimal : 0);

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutPutCodigo = paramterCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigo.Value.ToString();

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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

        //**28/08/2018
        //*******************LavadoActivos/MantenimientoOpracionesPasivas.aspx
        public DataSet ConsultaConfOperacionesPasivas(string sTipoConsulta, string sFiltro, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_CONS_PROD_CONF_OPER_PASIVAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_consulta", OracleDbType.NVarchar2, 200)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**28/08/2018
        //*******************LavadoActivos/MantenimientoOpPrecanceladas.aspx
        public Boolean GrabarOperacionesPrecanceladas(string sAccion, string sCodigoUsuario, string sPorcentajeDesde, string sPorcentajeHasta, string sDescripcion, string sNivelRiesgo, string sInputCodigo,
                                                    out string sOutPutCodigo, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_PROD_CONF_OPER_PRECANCEL", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 20)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_PorcDesde", OracleDbType.Decimal)).Value = sPorcentajeDesde;
            myCMD.Parameters.Add(new OracleParameter("Pn_PorcHasta", OracleDbType.Decimal)).Value = sPorcentajeHasta;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pn_NivelRiesgo", OracleDbType.Decimal)).Value = sNivelRiesgo;

            OracleParameter paramterCodigo = myCMD.Parameters.Add("Pn_codigo", OracleDbType.Decimal);
            paramterCodigo.Direction = ParameterDirection.InputOutput;
            paramterCodigo.Value = new OracleDecimal(Decimal.TryParse(sInputCodigo, out sDecimal) ? sDecimal : 0);

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutPutCodigo = paramterCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigo.Value.ToString();

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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

        //**28/08/2018
        //*******************LavadoActivos/MantenimientoOpPrecancelada.aspx
        public DataSet ConsultaOperacionesPrecancelada(string sTipoConsulta, string sFiltro, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_CONS_PROD_CONF_OPER_PRECANCE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_consulta", OracleDbType.NVarchar2, 200)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**28/08/2018
        //*******************LavadoActivos/GenerarMatriz.aspx
        public DataSet GenrarMatriz(string sCodigoEmpresa, string sFechaIncial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_GENERA_MATRIZ", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_fecIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_fecFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**28/08/2018
        //*******************LavadoActivos/GenerarMatriz.aspx
        public DataSet DatosMatriz(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_DATOS_MATRIZ", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_matriz", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**10/10/2018
        //*******************LavadoActivos/IngresoDeAlertas.aspx
        public DataSet TipoDePersonas(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_ALERTA_TIPO_PERSONA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**10/10/2018
        //*******************LavadoActivos/IngresoDeAlertas.aspx
        public DataSet ConsultaAlertas(string sCodigoTipoPersona, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_CONSULTA_ALERTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TIPO_PERSONA", OracleDbType.Decimal)).Value = sCodigoTipoPersona;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**10/10/2018
        //*******************LavadoActivos/IngresoDeAltertas.aspx
        public Boolean GrabarAlertas(string sAccion, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoUsuario, string sCodigoTipoPersona,
                                     string sCodigoAlerta, string sCodigoSocio, string sNumeroId, string sNombres, string sObservaciones, string sCodigoTerminal,
                                     string sNumeroAlertaInput, out string sOutPutNumeroAlerta, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_GUARDAR_ALERTAS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 20)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_persona", OracleDbType.Decimal)).Value = sCodigoTipoPersona;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_alerta", OracleDbType.Decimal)).Value = sCodigoAlerta;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodigoSocio, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pv_numero_id", OracleDbType.NVarchar2)).Value = sNumeroId;
            myCMD.Parameters.Add(new OracleParameter("pv_nombres", OracleDbType.NVarchar2)).Value = sNombres;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2)).Value = sCodigoTerminal;

            OracleParameter paramterNumeroAlerta = myCMD.Parameters.Add("pn_numero_alerta", OracleDbType.Decimal);
            paramterNumeroAlerta.Direction = ParameterDirection.InputOutput;
            paramterNumeroAlerta.Value = new OracleDecimal(Decimal.TryParse(sNumeroAlertaInput, out sDecimal) ? sDecimal : 0);

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutPutNumeroAlerta = paramterNumeroAlerta.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumeroAlerta.Value.ToString();

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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

        //**10/10/2018
        //*******************LavadoActivos/IngresoDeAlertas.aspx
        public DataSet ConsultaRegistroAlertas(string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_CONSULTA_REG_ALERTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy"))); ;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy"))); ;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**11/10/2018
        //*******************LavadoActivos/DiligenciaDeAlertas.aspx
        public Boolean GuardarDiligencias(string sCodigoUsuario, DataTable dt, out string sPVError, out string sError)
        {
            sPVError = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_PREVENCION_LAVADO.P_GRABA_DILIGENCIA";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("pn_numero_alerta", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_numero_alerta"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pv_observac_diligencia", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Pv_observac_diligencia"].ToString();

                OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //**10/10/2018
        //*******************LavadoActivos/DiligenciaDeAlertas.aspx
        public DataSet ConsultaAlertasDiligenciadas(string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_CONSULTA_ALERTAS_DILEG", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy"))); ;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy"))); ;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**23/10/2018
        //*******************LavadoActivos/GeneraMatrizCompara.aspx
        public DataSet GeneraMatrizCompara(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_DATOS_MATRIZ_COMPARA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_matriz", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);            

            return dt;
        }

        //**24/10/2018
        //*******************LavadoActivos/MantenimientoAltertas.aspx
        public Boolean GrabarAlertasDiligenciadas(string sAccion, string sCodigoUsuario, string sCodigoTipoPersona,string sCodigoAlerta,string sDescripcion, 
                                                  out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_MANTENIMIENTO_ALERTAS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 20)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_persona", OracleDbType.Decimal)).Value = sCodigoTipoPersona;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_alerta", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodigoAlerta, out sDecimal) ? sDecimal : -1);
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            
            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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

        //**27/02/2025
        //*******************LavadoActivos/--
        public DataSet datosSocioRestricAcred(string codigoPersona, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_DATOS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_persona", OracleDbType.Decimal)).Value = codigoPersona;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


        //**27/02/2025
        //*******************LavadoActivos/--
        public Boolean guardarSociosRestricAcred(string accion, string codigoPersona, string actaNumero, string fechaActa, string resolucion, 
                                                 string monto, string tipoCupo, string estado, string codigoEmpresa, string codigoAgencia, 
                                                 string codigoSucursal, string codigoUsuario, string nombreMaquina, string inputCodigoRestricAcred, 
                                                 out string outPutCodigoRestricAcred, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_GUARDA_SOCIOS_RESTRIC_ACRED", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 20)).Value = accion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_persona", OracleDbType.Decimal)).Value = codigoPersona;
            myCMD.Parameters.Add(new OracleParameter("pv_acta_numero", OracleDbType.NVarchar2, 200)).Value = actaNumero;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_acta", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaActa).ToString("dd/MM/yyyy"))); ;
            myCMD.Parameters.Add(new OracleParameter("pv_resolucion", OracleDbType.NVarchar2, 5000)).Value = resolucion;
            myCMD.Parameters.Add(new OracleParameter("pn_monto", OracleDbType.Decimal)).Value = monto;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_cupo", OracleDbType.NVarchar2, 200)).Value = tipoCupo;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = estado;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;

            OracleParameter paramterCodigo = myCMD.Parameters.Add("pn_codigo_restric_acred", OracleDbType.Decimal);
            paramterCodigo.Direction = ParameterDirection.InputOutput;
            paramterCodigo.Value = new OracleDecimal(Decimal.TryParse(inputCodigoRestricAcred, out sDecimal) ? sDecimal : 0);

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            outPutCodigoRestricAcred = paramterCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigo.Value.ToString();
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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

        //**27/02/2025
        //*******************LavadoActivos/--
        public DataSet busquedaSociosRestric(string tipoBusqueda, string paramVarchar, string paramNumber, string fechaInicial, string fechaFinal, 
                                             out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREVENCION_LAVADO.P_BUSQUEDA_SOCIOS_RESTRICCIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_param_varchar", OracleDbType.NVarchar2, 200)).Value = paramVarchar;
            myCMD.Parameters.Add(new OracleParameter("pn_param_number", OracleDbType.Decimal)).Value = paramNumber;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_SOCIOS_RES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
    }
}

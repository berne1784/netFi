using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;

namespace CapaDeDatosIncentivos
{
    public class clsIncentivos : clsConectar
    {
        public clsIncentivos(objGeneral obj)
            : base(obj)
        { }


        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDatasetFunciones(myCMD, out sError);
        }

        //05/09/2016
        //*******************Incentivos/MantenimientoAplicantes.aspx
        public DataSet CargarListadoAplicantes(out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_CONSULTA_APLICANTES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }


        //05/09/2016
        //*******************Incentivos/MantenimientoAplicantes.aspx
        public Boolean GrabarAplicantes(string sAccion,string sCodigoUsuario, string sCodAplicantes , string sDesAplicante,out string Mensaje, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_MANT_APLICANTES", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_APLICANTE", OracleDbType.Decimal)).Value = sCodAplicantes;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDesAplicante;            

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            Mensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
            }
            return r;
        }

        //05/09/2016
        //*******************Incentivos/MantenimientoConcepIncetivos.aspx
        public DataSet CargarLSTAplicantes(out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_LST_APLICANTES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //05/09/2016
        //*******************Incentivos/MantenimientoConcepIncetivos.aspx
        public DataSet CargarLSTConceptoIncentivo(out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_LST_CONCEP_INCENTIVOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //05/09/2016
        //*******************Incentivos/MantenimientoConcepIncetivos.aspx
        public Boolean GrabarConceptoIncentivos(string sAccion,string sCodigoUsuario, string sCodConcepIncen,string sDescripcion,string sDetCalculo,string sCodAplicante,
                                                out string Mensaje, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_MANT_CONCEP_INCEN", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CON_INCEN", OracleDbType.Decimal)).Value = sCodConcepIncen;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("PV_DETALLE_CALCULO", OracleDbType.NVarchar2, 2000)).Value = sDetCalculo;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_APLICANTE", OracleDbType.Decimal)).Value = sCodAplicante;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            Mensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
            }
            return r;
        }

        //07/09/2016
        //*******************Incentivos/MantenimientoTransacciones.aspx
        public DataSet CargarDatosSocio(string sCodSocio, out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_DATOS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
           
            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //06/09/2016
        //*******************Incentivos/MantenimientoTransacciones.aspx
        public DataSet CargarLSTTransacciones(string sCodSocio , string sCodEmpresa,string sFechaIni , string sFechaFin , string sEstado ,out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_LST_TRANSACCIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_FIN", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2, 200)).Value = sEstado;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //05/09/2016
        //*******************Incentivos/MantenimientoTransacciones.aspx
        public Boolean GrabarTransacciones(string sAccion,string sCodSocio,string sCodIncentivo, string sNumComprobante, string sFechaTransa,
                                           string sIngresoEgreso,string sTotTransa , string sObservaciones , string sCodEmpresa , string sCodSucursal , 
                                           string sCodUsuario , string sCodMaquina , string sSaldoTransa , string sUsuarioElimina, string sFechaElimina ,
                                           string sMoviEstado, string sCodMoviento,string sCodObsequio, out string sCodMoviSalida,out string Mensaje, out string sPvError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_MANT_TRANSA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;
            
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_INCEN", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodIncentivo, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PV_NUM_COMPRO", OracleDbType.NVarchar2, 200)).Value = sNumComprobante;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_TRANSA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaTransa).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PV_INGRESO_EGRESO", OracleDbType.NVarchar2, 200)).Value = sIngresoEgreso;
            myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_TRANSACCION", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotTransa, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PV_OBERVACIONES", OracleDbType.NVarchar2, 200)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.NVarchar2, 2000)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_MAQUINA", OracleDbType.NVarchar2 , 200)).Value = sCodMaquina;
            myCMD.Parameters.Add(new OracleParameter("PN_SALDO_TRANSA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSaldoTransa, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_USUARIO_ELIMINA", OracleDbType.Decimal)).Value = sUsuarioElimina;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_ELIMINA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaElimina).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PV_MOVI_ESTADO", OracleDbType.NVarchar2, 200)).Value = sMoviEstado;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_OBSEQUIO", OracleDbType.Decimal)).Value = sCodObsequio;
            
            OracleParameter paramter01 = myCMD.Parameters.Add("PN_CODIGO_MOVI", OracleDbType.Decimal);
            paramter01.Direction = ParameterDirection.InputOutput;
            paramter01.Value = sCodMoviento;
           
            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodMoviSalida = paramter01.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter01.Value.ToString();
            Mensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
            }
            return r;
        }

        //08/09/2016
        //*******************Incentivos/MantenimientoObsequio.aspx
        public DataSet ListaObsequios(string sTipo, string sOrden, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_LST_OBSEQUIOS_FINAN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_TIPO", OracleDbType.Decimal)).Value = sTipo;
            
            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("PN_ORDEN", OracleDbType.Decimal)).Value = sOrden;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }


        //08/09/2016
        //*******************Incentivos/MantenimientoObsequios.aspx
        public Boolean GrabarObsequios(string sAccion, string sCodigoUsuario, string sCodObsequio,string sDescripcion,string sValEqui, 
                                       byte[] bImagen, string sTipoObsequio, string sPredeterminado, string sOrden, string sCodigoProducto,
                                       string sEstado, out string Mensaje, out string sPvError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_MANT_OBSEQUIO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_OBSEQUIO", OracleDbType.Decimal)).Value = sCodObsequio;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_EQUI", OracleDbType.NVarchar2, 200)).Value = new OracleDecimal(Decimal.TryParse(sValEqui, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pb_imagen", OracleDbType.Blob)).Value = bImagen;
            myCMD.Parameters.Add(new OracleParameter("PN_TIPO", OracleDbType.Decimal)).Value = sTipoObsequio;
            myCMD.Parameters.Add(new OracleParameter("Pn_predeterminado", OracleDbType.Decimal)).Value = sPredeterminado;
            myCMD.Parameters.Add(new OracleParameter("Pn_orden", OracleDbType.Decimal)).Value = sOrden;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigo_producto", OracleDbType.NVarchar2, 200)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = sEstado;
            
            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            Mensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
            }
            return r;
        }

        //08/09/2016
        //*******************Incentivos/MantenimientoObsequio.aspx
        public DataSet ListaObsequiosTransa(out string sError, out string sPvError)
        {            
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_LISTA_OBSEQUIOS_TRANSA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
           
            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //08/09/2016
        //*******************Incentivos/MantenimientoObsequio.aspx
        public DataSet ListaObsequiosTransa(string sCodObsequio, out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_LST_VAL_OBSEQUIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_OBSEQUIO", OracleDbType.Decimal)).Value = sCodObsequio;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //08/09/2016
        //*******************Incentivos/MNFEsatdoCuenta.aspx
        public DataSet EstCuenDatosSocio(string sCodEmpresa, string sCodSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTADO_CUENTA_MNF.P_DATOS_CABECERA_MNF", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;

            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //08/09/2016
        //*******************Incentivos/MNFEsatdoCuenta.aspx
        public DataSet EstCuenMivimientos(string sCodEmpresa, string sCodSocio,string sFechaIni,string sFechaFin, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTADO_CUENTA_MNF.P_MOVIMIENTOS_CUENTA_MNF", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaInicio", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_Saldos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_Momvimientos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //15/01/2019
        //*******************Incentivos/MantenimientoObsequios.aspx
        public DataSet ListaTipoPremios(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_LISTA_TIPOS_PREMIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //--15/01/2019
        //*******************Incentivos/MantenimientoObsequios.aspx
        public DataSet ListaFotoObsequio(string sCodigoObsequio, string sTipo, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_LST_OBSEQUIO_FOTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_OBSEQUIO", OracleDbType.Decimal)).Value = sCodigoObsequio;
            myCMD.Parameters.Add(new OracleParameter("PN_TIPO", OracleDbType.Decimal)).Value = sTipo;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //--07/04/2022
        //*******************Incentivos/<BandejaEntrgaPremios.aspx
        public DataSet ListaFotoPremio(string sCodigoMovimiento, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_LST_PREMIO_FOTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MOVIMIENTO", OracleDbType.Decimal)).Value = sCodigoMovimiento;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }


        //--22/07/2019
        //*******************Incentivos/BandejaEntregaObsequios.aspx
        public DataSet ListaObsequiosEntrega(string rolUser, string sCodigoSocio,string sCodigoSucursal, string sFechaInicial,string sFechaFinal, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_BANDEJA_PREMIOS_ENTREGAR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_RO", OracleDbType.NVarchar2, 10)).Value = rolUser;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio.Length != 0 ? sCodigoSocio : "0";
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_FIN", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }


        //23/07/2019
        //*******************Incentivos/BandejaEntregaObsequios.aspx
        public Boolean ActualizarBandeja(string estado, string sCodigoMovimiento, string sCodigoUsuario,string sCodigoSucursal, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_ENTREGA_PREMIO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2, 1)).Value = estado;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MOVIMIENTO", OracleDbType.Decimal)).Value = sCodigoMovimiento;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal ;
            
            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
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

        //29/02/2022
        //*******************Incentivos/BandejaEntregaObsequios.aspx
        public Boolean ActualizarBandejaControl(DataTable dt, out string sPvError, out string sError)
        {
            sPvError = "";
            sError = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = false;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand("PK_INCENTIVOS.P_ENTREGA_PREMIO_CONTROL", cn);
                myCMD.Transaction = myTrans;
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2, 1)).Value = dt.Rows[i]["ESTADO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MOVIMIENTO", OracleDbType.Decimal)).Value =dt.Rows[i]["CODIGO_MOVIMIENTO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_SOCIO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_INCENTIVO", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_INCENTIVO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_COMPROB", OracleDbType.NVarchar2, 20)).Value = dt.Rows[i]["NUMERO_COMPROB"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_TRANSACCION", OracleDbType.Decimal)).Value = dt.Rows[i]["TOTAL_TRANSACCION"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_OBERVACIONES", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["OBSERVACIONES"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_OBSEQUIO", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_OBSEQUIO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_USUARIO_ENTREGA", OracleDbType.Decimal)).Value = dt.Rows[i]["USUARIO_ENTREGA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUC_RETIRA", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_SUC_RETIRA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUC_ENTREGA", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_SUC_ENTREGA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_PROD_CODIGO", OracleDbType.NVarchar2, 20)).Value = dt.Rows[i]["PROD_CODIGO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_DETALLE_PREMIO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["DETALLE_PREMIO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_CANTIDAD", OracleDbType.Decimal)).Value = dt.Rows[i]["CANTIDAD"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_GESTION_PROVEEDOR", OracleDbType.Decimal)).Value = dt.Rows[i]["GESTION_PROVEEDOR"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_ENVIO_AGENCIA", OracleDbType.Decimal)).Value = dt.Rows[i]["ENVIO_AGENCIA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_SUCURSAL"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_USUARIO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_RECIBE_AGENCIA", OracleDbType.Decimal)).Value = dt.Rows[i]["RECIBE_AGENCIA"].ToString();
                OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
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

        //--23/07/2019
        //*******************Incentivos/BandejaEntregaObsequios.aspx
        public DataSet DatosImpresionObsequios(string sCodigoMovimiento, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_DATOS_IMPRESION_OBSEQUIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sCodigoMovimiento;
            
            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

    }
}

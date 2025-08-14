using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using System.Collections;
using Oracle.DataAccess.Types;

namespace CapaDeDatos
{
    public class clsImpresiones : clsConectar
    {
        public clsImpresiones(objGeneral obj)
            : base(obj)
        { }
        public clsImpresiones(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public DataSet CargarImpresionApertura(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoSucursal,string sCodigoAgencia, 
                                                string sCodigoUsuario, string SNumMov, string sFechaBus, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_IMPRESIONES.P_BUSQUEDA_CABECERA_APERTURA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_movimiento_ot", OracleDbType.Decimal)).Value = SNumMov;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_busqueda", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaBus).ToString("dd/MM/yyyy")));
                //sFechaBus;
            OracleParameter paramter = myCMD.Parameters.Add("Pn_Apertura_efectivo", OracleDbType.Decimal);
            paramter.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_Apertura_cheques", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_carga_cabecera", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_carga_efectivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_datos_apertura_cheques", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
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

        //JCH//////////////////////////////////////////////////

        public DataSet p_busqueda_cierre_caja(string sCodigoEmpresa, string sCodApert, string sCodCierre, out string sError)
        {
            OracleCommand comando = new OracleCommand(" pk_impresiones.p_busqueda_cierre_caja", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("pn_codigo_apertura", OracleDbType.Decimal)).Value = sCodApert;
            comando.Parameters.Add(new OracleParameter("pn_codigo_cierre", OracleDbType.Decimal)).Value = sCodCierre;
            comando.Parameters.Add("c_carga_cierre_caja", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        //busquedas ingreso socio

        public DataSet p_bsolingre_natural(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_bsolingre_natural", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_bsolingre_natural", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_bsolingre_juridica(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_bsolingre_juridica", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            
            myCMD.Parameters.Add("c_bsolingre_juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_bsolingre_informales(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_bsolingre_informales", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            
            myCMD.Parameters.Add("c_bsolingre_informales", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_obtiene_socios_gen(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_obtiene_socios_gen", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("c_obtiene_socios_gen", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


    }

}

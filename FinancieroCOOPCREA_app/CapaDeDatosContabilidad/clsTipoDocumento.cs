using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using CapaDeDatos;

namespace CapaDeDatosContabilidad
{
    public class clsTipoDocumento : clsConectar
    {
        public clsTipoDocumento(objGeneral obj)
            : base(obj)
        { }
        public clsTipoDocumento(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public DataSet CargarDatos(string sCodigoPeriodo, string sCodigoEmpresa, string sCodigoSucursal,
                                    string sCodigoAgencia, string sCodigoMoneda, string sCodigoDocumento,
                                    string sDescripcionDocumento, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.lsttipodocumentos", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            comando.Parameters.Add(new OracleParameter("codigomoneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comando.Parameters.Add(new OracleParameter("codigotipodocumento", OracleDbType.NVarchar2)).Value = sCodigoDocumento;
            comando.Parameters.Add(new OracleParameter("descripciontipodocumento", OracleDbType.NVarchar2)).Value = sDescripcionDocumento;
            comando.Parameters.Add("C_DOCUMENTOS1", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_DOCUMENTOS2", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public Boolean GrabarDatos(string sCodigoUsuario, string sCodigoPeriodo, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia,
                                    string sCodigoMoneda, string sCodigoTipoDoc, string sDescripcionDoc, string sDocPartInicio,
                                    string sDocNum, string sDocCueSum, string sConCodigo, string sDocCredDeb, string sDocCaul,
                                    string sDocRetencion, string sDocContable, string sTipo, out string sMensaje, out string sPV_Error, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.ingmodeletipodocumentos", cn);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            comando.Parameters.Add(new OracleParameter("codigomoneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comando.Parameters.Add(new OracleParameter("codigotipodocumento", OracleDbType.Decimal)).Value = sCodigoTipoDoc;
            comando.Parameters.Add(new OracleParameter("descripciontipodocumento", OracleDbType.NVarchar2)).Value = sDescripcionDoc;
            comando.Parameters.Add(new OracleParameter("tipodocumentoparteini", OracleDbType.NVarchar2)).Value = sDocPartInicio;
            comando.Parameters.Add(new OracleParameter("tipodocumentonumero", OracleDbType.NVarchar2)).Value = sDocNum;
            comando.Parameters.Add(new OracleParameter("tipodocumentocueparasum", OracleDbType.NVarchar2)).Value = sDocCueSum;
            comando.Parameters.Add(new OracleParameter("tipoconcodigo", OracleDbType.Decimal)).Value = sConCodigo;
            comando.Parameters.Add(new OracleParameter("tipodocumentocredeb", OracleDbType.NVarchar2)).Value = sDocCredDeb;
            comando.Parameters.Add(new OracleParameter("tipodocumentocual", OracleDbType.Decimal)).Value = sDocCaul;
            comando.Parameters.Add(new OracleParameter("tipodocumentoretencion", OracleDbType.Decimal)).Value = sDocRetencion;
            comando.Parameters.Add(new OracleParameter("tipodocumentocontable", OracleDbType.Decimal)).Value = sDocContable;
            comando.Parameters.Add(new OracleParameter("tipo", OracleDbType.NVarchar2)).Value = sTipo;

            OracleParameter paramter1 = comando.Parameters.Add("mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramterError = comando.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean bb = GrabarActualizarEliminar(comando, out sError);

            sMensaje = paramter1.Value.ToString();
            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            return bb;
        }
    }
}

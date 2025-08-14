using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;

namespace CapaDeDatosImagenes
{
    public class clsImagenes : clsConectar
    {
        public clsImagenes(objGeneral obj)
            : base(obj)
        { }


        //******17/02/2017
        //***********~/Facturacion/Cheques.aspx
        public DataSet ConsultaCheques(string sCodEmpresa, string sCodCliente, string sFechaIncial, string sFechaFinal, string sEstado, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("imagenes.p_consulta_cheques_imagen", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_cliente", OracleDbType.NVarchar2, 200)).Value = sCodCliente;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date, 200)).Value = Convert.ToDateTime(sFechaIncial);
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = Convert.ToDateTime(sFechaFinal);
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = sEstado;

            myCMD.Parameters.Add("c_errores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_lista_cheques", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet d = DevolverDataSet(myCMD, out sError);

            return d;
        }


        public Boolean GuardarImagenes(string sNumIdCheque, byte[] sImgCheque, string sNumEmpresa, string sCodUsuario, string sTerminal,
                                       string sDescripcion, string sNumeroImage, string sSolicitud, out string sNumImagen, out string sMensaje, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "imagenes.p_guadar_imagenes";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_id_cheque", OracleDbType.Decimal)).Value = sNumIdCheque;
            myCMD.Parameters.Add(new OracleParameter("pb_imagen", OracleDbType.Blob)).Value = sImgCheque;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sNumEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion", OracleDbType.NVarchar2, 200)).Value = sDescripcion;

            //myCMD.Parameters.Add(new OracleParameter("pn_numero_imagen", OracleDbType.Decimal)).Value = (Decimal.TryParse(sNumeroImage, out sDecimal) ? sDecimal : 0);

            OracleParameter paramterNumImagen = myCMD.Parameters.Add("pn_numero_imagen", OracleDbType.Decimal, 200);
            paramterNumImagen.Direction = ParameterDirection.InputOutput;
            paramterNumImagen.Value = (Decimal.TryParse(sNumeroImage, out sDecimal) ? sDecimal : 0); ;

            myCMD.Parameters.Add(new OracleParameter("pv_solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;

            OracleParameter parameterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            parameterMensaje.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sNumImagen = paramterNumImagen.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumImagen.Value.ToString();
            sMensaje = parameterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterMensaje.Value.ToString();
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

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

        //***25/04/2017
        //******~/Productos/mantenimietoProductos.aspx
        public Boolean GuardarImagenesProd(string sCodigoProducto, byte[] sImgCheque, string sNumEmpresa, string sCodUsuario, string sTerminal,
                                           string sDescripcion, string sNumeroImage, string sSolicitud, out string sNumImagen, out string sMensaje, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "imagenes.p_guadar_img_productos";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto", OracleDbType.NVarchar2, 200)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pb_imagen", OracleDbType.Blob)).Value = sImgCheque;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sNumEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion", OracleDbType.NVarchar2, 200)).Value = sDescripcion;

            OracleParameter paramterNumImagen = myCMD.Parameters.Add("pn_numero_imagen", OracleDbType.Decimal, 200);
            paramterNumImagen.Direction = ParameterDirection.InputOutput;

            paramterNumImagen.Value = (Decimal.TryParse(sNumeroImage, out sDecimal) ? sDecimal : 0); ;

            myCMD.Parameters.Add(new OracleParameter("pv_solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;

            OracleParameter parameterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            parameterMensaje.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sNumImagen = paramterNumImagen.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumImagen.Value.ToString();
            sMensaje = parameterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterMensaje.Value.ToString();
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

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

        //***25/04/2017
        //******~/Productos/mantenimietoProductos.aspx
        public DataSet ListaImagenesProd(string sCodigoProducto, string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("imagenes.p_consulta_img_productos", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto", OracleDbType.NVarchar2, 200)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;

            myCMD.Parameters.Add("c_errores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_imagenes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet d = DevolverDataSet(myCMD, out sError);

            return d;
        }

        //***28/07/2017
        //******~/Nomina/mantEmp.aspx
        public Boolean GuardarImagenesEmpleados(string sCodigoEmpleado, byte[] sImgCheque, string sNumEmpresa, string sCodUsuario, string sTerminal,
                                                string sDescripcion, string sNumeroImage, string sSolicitud, out string sNumImagen, out string sMensaje, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_GUADAR_IMAGENES_EMPLEADOS";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;
            myCMD.Parameters.Add(new OracleParameter("pb_imagen", OracleDbType.Blob)).Value = sImgCheque;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sNumEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion", OracleDbType.NVarchar2, 200)).Value = sDescripcion;

            OracleParameter paramterNumImagen = myCMD.Parameters.Add("pn_numero_imagen", OracleDbType.Decimal, 200);
            paramterNumImagen.Direction = ParameterDirection.InputOutput;
            paramterNumImagen.Value = (Decimal.TryParse(sNumeroImage, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("pv_solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;

            OracleParameter parameterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            parameterMensaje.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sNumImagen = paramterNumImagen.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumImagen.Value.ToString();
            sMensaje = parameterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterMensaje.Value.ToString();
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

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

    }
}

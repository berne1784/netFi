using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using CapaDeDatos;

namespace CapaDatosGeneradorReportes
{
    public class clsUsuariosPermisos : clsConectar
    {
        objGeneral objp;
        public clsUsuariosPermisos(objGeneral Obj)
            : base(Obj)
        {
            objp = Obj;
        }

        public clsUsuariosPermisos(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        {
            objp = new objGeneral();
        }

        public DataSet CargarDatosUsuarios(out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_GENERADOR_REPORTES.lst_usuarios_sistema", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("c_usuarios", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargarDatosReportesUsuarios(string sCodigoUsuario, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_GENERADOR_REPORTES.lst_reportes_usuario", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigousuariop", OracleDbType.NVarchar2, 200)).Value = sCodigoUsuario;
            comando.Parameters.Add("c_reportes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public Boolean GrabarDatosPermisos(string sCodigoGrupo, string sCodigoUsuario, decimal iOrden, string sTipo, 
                                            out string sMensaje, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_GENERADOR_REPORTES.ingdel_reporte_usuario", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigogrupop", OracleDbType.NVarchar2, 20)).Value = sCodigoGrupo;
            comando.Parameters.Add(new OracleParameter("codigousuariop", OracleDbType.NVarchar2, 20)).Value = sCodigoUsuario;
            comando.Parameters.Add(new OracleParameter("ordenp", OracleDbType.Decimal)).Value = iOrden;
            comando.Parameters.Add(new OracleParameter("tipo", OracleDbType.NVarchar2, 200)).Value = sTipo;
            OracleParameter paramter1 = comando.Parameters.Add("mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean bb = GrabarActualizarEliminar(comando, out sError);
            if (bb)
                sMensaje = paramter1.Value.ToString();
            else
                sMensaje = "";
            return bb;
        }
    }
}

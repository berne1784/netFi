using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

public class HaeaderBodyBatchRequest
{
    public HeaderBatch header { get; set; }
    public List<BodyBatch> listBody { get; set; }
}

public class HeaderBatch
{
    public int codigoBatchCabecera { get; set; }
    public int codigoBatchId { get; set; }
    public int codigoEmpresa { get; set; }
    public int codigoMoneda { get; set; }
    public int codigoActFinanciera { get; set; }
    public int codigoProducto { get; set; }
    public string diasMes { get; set; }
    public string mes { get; set; }
    public string diaSemana { get; set; }
    public string anio { get; set; }
    public int codigoUsuario { get; set; }
    public string descripcion { get; set; }

    public HeaderBatch()
    {
        codigoBatchCabecera = 0;
        codigoBatchId = 0;
    }
}

public class BodyBatch
{
    public int codigoBatchDetalle { get; set; }
    public int codigoBatchCabecera { get; set; }
    public string hora { get; set; }
    public string minutos { get; set; }
    public string segundos { get; set; }

    public BodyBatch()
    {
    }
}

public class DeleteBodyBatchRequest
{
    public int codigoBatchCabecera { get; set; }
    public List<BodyBatch> listBody { get; set; }
}

public class UpdateBatchModel
{
    public int updateHeader { get; set; }
    public int updateBody { get; set; }
    public String mesageUpdate { get; set; }
    public bool update { get; set; }
}

public class AddItemsBodyBatchRequest
{
    public long codeBatchId { get; set; }
    public long codeHeaderBatchId { get; set; }
    public long codeUserDelete { get; set; }
    public List<BodyBatch> listBodyBatch { get; set; }
}

public class DeleteItemsBodyBatchRequest
{
    public HeaderBatch header { get; set; }
    public List<BodyBatch> listBody { get; set; }
}
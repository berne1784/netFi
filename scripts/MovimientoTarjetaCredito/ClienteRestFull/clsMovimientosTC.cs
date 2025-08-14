using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de clsMovimientosTC
/// </summary>
public class clsMovimientosTC
{
    public clsMovimientosTC()
    {
        
    }

    public class MesesConsultaMovimientos
    {
        public List<MesesConsulta> fechasConsulta { get; set; }
    }
    public class MesesConsulta
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Year { get; set; }
        public string Mounth { get; set; }
        public string FInicial { get; set; }
        public string FFinal { get; set; }
    }
}
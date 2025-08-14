using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for clsCabezera
/// </summary>
public class clsSentinel
{
    public int riskMatrixId { get; set; }
    public string objectiveId { get; set; }
    public string classificationId { get; set; }
    public List<factors> factors { get; set; }
}

public class factors
{
    public string factor { get; set; }
    public string value { get; set; }
}

public class RespuestaSentinel
{
    public int riskMatrixId { get; set; }
    public string objectiveId { get; set; }
    public string classificationId { get; set; }
    public int score { get; set; }
    public string riskLevel { get; set; }
    public int time { get; set; }
    public int statusCode { get; set; }
 //   public int missingFactors { get; set; }
}

public class missingFactors
{
    public int factorId { get; set; }
    public string name { get; set; }
    public string dataType { get; set; }
}

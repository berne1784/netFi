using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosScoringCrediticio.Models
{
    public class ResponseScoringCrediticio
    {
        public string res_id { get; set; }
        public List<Details> details { get; set; }
    }

    public class Details
    {
        public long score { get; set; }
        public ScoreDetail score_exp { get; set; }
        public string rating { get; set; }
        public int rating_code { get; set; }
    }

    public class ScoreDetail
    {

    }
}
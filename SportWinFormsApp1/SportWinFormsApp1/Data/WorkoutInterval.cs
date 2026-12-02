using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportWinFormsApp1.Data
{
    public class WorkoutInterval
    {
        [Key]
        public int Id { get; set; }
        public int WorkoutId { get; set; }
        public double Avg { get; set; }
        public double Max { get; set; }
        public double Min { get; set; }
    }
}

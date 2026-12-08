using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SportWinFormsApp1.modles.Atributies;

namespace SportWinFormsApp1.Data
{
    public class WorkoutInterval
    {
        [Key]
        
        public int Id { get; set; }

        
        public int WorkoutId { get; set; }

        [ColumnTitle("Средний пульс")]
        [ColumnVisibleAttribute(true)]
        [ColumnWidthAttribute(150)]
        public double Avg { get; set; }

        [ColumnTitle("Максимальный пульс")]
        [ColumnVisibleAttribute(true)]
        [ColumnWidthAttribute(150)]
        public double Max { get; set; }

        [ColumnTitle("Минимальный пульс")]
        [ColumnVisibleAttribute(true)]
        [ColumnWidthAttribute(150)]
        public double Min { get; set; }
    }
}

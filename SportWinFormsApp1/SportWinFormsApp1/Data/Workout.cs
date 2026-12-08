using System.ComponentModel.DataAnnotations;
using SportWinFormsApp1.modles.Atributies;

namespace SportWinFormsApp1.Data
{
    public class Workout
    {
        [Key]
        [ColumnTitle("Id")]
        public int Id { get; set; }

        [ColumnTitle("Имя файла")]
        [ColumnVisibleAttribute(true)]
        [ColumnWidthAttribute(150)]
        public string FileName { get; set; }

        [ColumnTitle("Дата и время тренировки")]
        [ColumnVisibleAttribute(true)]
        [ColumnWidthAttribute(150)]
        public DateTime DateTime { get; set; }

        [ColumnTitle("Общая дистанция")]
        [ColumnVisibleAttribute(true)]
        [ColumnWidthAttribute(100)]
        public double Distance { get; set; }

        
    }

   
    
}


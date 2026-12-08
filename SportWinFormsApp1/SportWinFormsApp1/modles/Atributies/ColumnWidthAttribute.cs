using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportWinFormsApp1.modles.Atributies
{
    
    public class ColumnWidthAttribute : Attribute
    {
        public int Value { get; set; }
        public ColumnWidthAttribute(int value)
        {
            Value = value;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportWinFormsApp1.modles.Atributies
{
    
    public class ColumnVisibleAttribute : Attribute
    {
        public bool Value { get; set; }
        public ColumnVisibleAttribute(bool value)
        {
            Value = value;
        }
    }
}

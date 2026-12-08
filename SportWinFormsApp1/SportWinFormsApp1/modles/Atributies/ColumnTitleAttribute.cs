using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportWinFormsApp1.modles.Atributies
{
    public class ColumnTitleAttribute: Attribute
    {
        public string Value {  get; set; }
        public ColumnTitleAttribute(string value)
        {
            Value = value;
        }
    }
    }


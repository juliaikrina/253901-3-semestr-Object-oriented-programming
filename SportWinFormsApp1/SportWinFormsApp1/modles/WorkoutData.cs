using SportWinFormsApp1.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportWinFormsApp1.modles
{
    public class WorkoutData
    {
        public Workout Workout { get; set; }

        public List<WorkoutInterval> Intervals { get; set; }
    }

}

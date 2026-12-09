using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportWinFormsApp1.modles
{
    public class WorkoutReaderFactory
    {
        public IWorkoutReader Create(string fileName)
        {
            return Path.GetExtension(fileName).ToLower() switch
            {
                ".json" => new JsonReader(),
                ".fit" => new FitReader(),

                _ => throw new NotSupportedException(
                    "Формат файла не поддерживается.")
            };
        }
    }

}

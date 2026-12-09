using SportWinFormsApp1.Data;
using SportWinFormsApp1.modles.Activity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SportWinFormsApp1.modles
{
    public class JsonReader : IWorkoutReader
    {
        public WorkoutData Read(string fileName)
        {
            var content = File.ReadAllText(fileName);

            var data = JsonSerializer.Deserialize<ActivityModel>(content);

            if (data == null || data.DeviceLog == null)
                throw new Exception("Пустой файл.");

            var header = data.DeviceLog.Header;

            var workout = new Workout
            {
                FileName = Path.GetFileName(fileName),
                Distance = header.Distance,
                DateTime = header.DateTime,
            };

            var intervals = data.DeviceLog.Windows
                .Select(x => new WorkoutInterval
                {
                    Avg = Math.Round((x.Window.HR.FirstOrDefault()?.Avg ?? 0) * 60, 1),
                    Max = Math.Round((x.Window.HR.FirstOrDefault()?.Max ?? 0) * 60, 1),
                    Min = Math.Round((x.Window.HR.FirstOrDefault()?.Min ?? 0) * 60, 1)
                })
                .ToList();

            return new WorkoutData
            {
                Workout = workout,
                Intervals = intervals
            };
        }
    }

}

using Dynastream.Fit;
using SportWinFormsApp1.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportWinFormsApp1.modles
{
    public class FitReader : IWorkoutReader
    {
        public WorkoutData Read(string fileName)
        {
            var fitData = ReadFitData(fileName);

            var session = fitData.Sessions.FirstOrDefault();

            if (session == null)
                throw new Exception("В FIT-файле отсутствует информация о тренировке.");

            var workout = new Workout
            {
                FileName = Path.GetFileName(fileName),

                DateTime = session.GetStartTime()?.GetDateTime()
                       ?? System.DateTime.MinValue,

                Distance = (int)(session.GetTotalDistance() ?? 0)
            };

            var intervals = fitData.Laps
                .Select(record => new WorkoutInterval
                {
                 
                    Avg = (int)(record.GetAvgHeartRate() ?? 0),
                    Min = (int)(record.GetMinHeartRate() ?? 0),
                    Max = (int)(record.GetMaxHeartRate() ?? 0),

                })
                .ToList();

            return new WorkoutData
            {
                Workout = workout,
                Intervals = intervals
            };
        }

        private FitData ReadFitData(string fileName)
        {
            var data = new FitData();

            var decode = new Decode();
            var broadcaster = new MesgBroadcaster();

            decode.MesgEvent += broadcaster.OnMesg;
            decode.MesgDefinitionEvent += broadcaster.OnMesgDefinition;

            broadcaster.RecordMesgEvent += data.OnRecordMesg;
            broadcaster.SessionMesgEvent += data.OnSessionMesg;
            broadcaster.LapMesgEvent += data.OnLapMesg;

            using var stream = new FileStream(
                fileName,
                FileMode.Open,
                FileAccess.Read);

            decode.Read(stream);

            return data;
        }
    }

}

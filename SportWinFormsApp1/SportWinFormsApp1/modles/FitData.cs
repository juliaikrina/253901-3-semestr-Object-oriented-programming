using Dynastream.Fit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportWinFormsApp1.modles
{
    public class FitData
    {
        public List<RecordMesg> Records { get; } = new();

        public List<SessionMesg> Sessions { get; } = new();

        public List<LapMesg> Laps { get; } = new();

        public void OnRecordMesg(object sender, MesgEventArgs e)
        {
            Records.Add((RecordMesg)e.mesg);
        }

        public void OnSessionMesg(object sender, MesgEventArgs e)
        {
            Sessions.Add((SessionMesg)e.mesg);
        }

        public void OnLapMesg(object sender, MesgEventArgs e)
        {
            Laps.Add((LapMesg)e.mesg);
        }
    }

}

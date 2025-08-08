using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1_Facade
{
    internal class Home­Theater­Facade
    {
        public Projector Projector { get; }
        public SoundSystem SoundSystem { get; }
        public StreamingService StreamingService { get; }
        public HomeTheaterFacade(Projector projector , SoundSystem soundSystem , StreamingService streamingService)
        {
            Projector = projector;
            SoundSystem = soundSystem;
            StreamingService = streamingService;
        }
        public void StartMovie(string title, int volume = 50)
        {
            Projector.TurnOn();
            SoundSystem.SetVolume(volume);
            StreamingService.PlayMovie(title);
        }
        public void StopMovie()
        {
            StreamingService.StopMovie();
            Projector.TurnOff();
            SoundSystem.Mute();
        }
    }
}

/*Задание 1
Создайте класс Home­Theater­Facade, который упрощает управление домашним кинотеатром:

Классы подсистем:
Projector с методами TurnOn() и TurnOff().
SoundSystem с методами SetVolume(int volume) и Mute().
StreamingService с методами PlayMovie(string title) и StopMovie().
Фасад:
Создайте методы StartMovie(string title) (включает проектор, настраивает звук, запускает фильм) и StopMovie() (останавливает фильм, выключает проектор и звук).
Пример использования:

HomeTheaterFacade theater = new HomeTheaterFacade(
    new Projector(),
    new SoundSystem(),
    new StreamingService()
);

theater.StartMovie("Inception");
// Projector is ON
// Volume set to 50
// Playing movie: Inception

theater.StopMovie();
// Stopping movie: Inception
// Projector is OFF
// Sound is muted


*/
namespace Task1_Facade
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HomeTheaterFacade theater = new HomeTheaterFacade(
    new Projector() ,
    new SoundSystem() ,
    new StreamingService()
);

            theater.StartMovie("Inception");
            // Projector is ON
            // Volume set to 50
            // Playing movie: Inception

            theater.StopMovie();
            // Stopping movie: Inception
            // Projector is OFF
            // Sound is muted

        }
    }
}

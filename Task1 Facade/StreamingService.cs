namespace Task1_Facade
{
    public class StreamingService
    {
        public void PlayMovie(string title)
        {
            Console.WriteLine($"Playing movie: {title}");
        }
        public void StopMovie()
        {
            Console.WriteLine("Stopping movie");
        }
    }
}
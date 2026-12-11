// здесь будет видна работа TagsCloudVisualization

namespace TagsCloud
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var path = Path.Combine("../" + "../" + "../" + "text.txt");
            Console.WriteLine(path);
            var textInFile = File.ReadAllText(path);
            Console.WriteLine(textInFile);

        }
    }
}

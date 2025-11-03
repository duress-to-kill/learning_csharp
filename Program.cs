// LearningCsProject is a top-level namespace where I can collect various unrelated toy programs and experiments
namespace LearningCsProject
{
  // ImageApiTool will be a CLI tool for talking to an image tagging and indexing web service over HTTPS
  namespace ImageApiTool
  {
    // Program will be the main class for the CLI tool
    class Program
    {
      static void Main(string[] args)
      {
        Console.WriteLine(
            args switch {
            null => "Argument required",
            ["help"] => "Help is not yet available",
            _ => "Unrecognized argument",
            }
            );
      }
    };
  };
};

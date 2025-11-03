using System;
using System.Diagnostics;

// LearningCsProject is a top-level namespace where I can collect various unrelated toy programs and experiments
namespace LearningCsProject
{
  // ImageApiTool will be a CLI tool for talking to an image tagging and indexing web service over HTTPS
  namespace ImageApiTool
  {
    // Program will be the main class for the CLI tool
    //class Program : ITool
    class Program
    {
      public static void EntryPoint(string[] args)
      {
        ModeHandler handler = GetHandler(args);
        handler(args);
      }

      static ModeHandler GetHandler(string[] args)
      {
        return args switch
        {
          [] => Help,
          ["help"] => Help,
          _ => DefaultHandler,
        };
      }

      delegate void ModeHandler(string[] args);

      static void Help(string[] _)
      {
        Console.WriteLine("Help is not yet available");
      }

      static void DefaultHandler(string[] args)
      {
        Console.WriteLine($"I read these arguments: {string.Join(" ", args)}");
      }
    };
  };

  class ToolSelector
  {
    public static void Main(string[] args)
    {
      string ExecutableName = System.Diagnostics.Process.GetCurrentProcess().ProcessName;

      Tool tool = ExecutableName switch {
        _ => ImageApiTool.Program.EntryPoint,
      };

      tool(args);
    }

  }

  /*
  interface ITool
  {
    abstract static void EntryPoint(string[] args);
  }
  */

  delegate void Tool(string[] args);
};

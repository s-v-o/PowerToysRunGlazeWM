using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;

namespace PowerToysRunGlazeWM
{

  public class WindowInfo
  {
    public string Title { get; set; }
    public int Handle { get; set; }
  }

  public class QueryService
  {

    public List<WindowInfo> Query()
    {
      var process = new Process
      {
        StartInfo = new ProcessStartInfo
        {
          FileName = @"C:\Program Files\glzr.io\GlazeWM\cli\glazewm.exe",
          Arguments = "query windows",
          RedirectStandardOutput = true,
          UseShellExecute = false,
          CreateNoWindow = true
        }
      };

      process.Start();
      string output = process.StandardOutput.ReadToEnd();
      process.WaitForExit();

      var result = new List<WindowInfo>();

      using (JsonDocument doc = JsonDocument.Parse(output))
      {
        var windows = doc.RootElement.GetProperty("data").GetProperty("windows");
        foreach (var window in windows.EnumerateArray())
        {
          if (window.GetProperty("type").GetString() == "window")
          {
            result.Add(new WindowInfo
            {
              Title = window.GetProperty("title").GetString(),
              Handle = window.GetProperty("handle").GetInt32()
              //Handle = window.GetProperty("handle").GetInt32()
            });
          }
        }
      }

      return result;
    }

  }
}
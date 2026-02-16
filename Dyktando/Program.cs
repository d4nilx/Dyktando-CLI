using System.Diagnostics;
using System.Threading;
using System.Linq; 
using System.IO;


string voice = "Zosia"; 
int wordsPerChunk = 2;  
int pauseTime = 1000;  

string rawText = "";
try
{
    rawText = File.ReadAllText("text.txt");
}

catch(FileNotFoundException)
{
    Console.WriteLine("File not found!");
    Console.WriteLine("Check your file once again");
    return;
}

var sentences = rawText.Split(new[] { '.', ';' }, StringSplitOptions.RemoveEmptyEntries);

Console.WriteLine("---------------------------------------------------------------");
Console.WriteLine($"Mode: {wordsPerChunk} words -> {pauseTime/1000}s pause.");
Console.WriteLine("---------------------------------------------------------------");

foreach (var sentence in sentences)
{
    var cleanSentence = sentence.Trim();
    if (string.IsNullOrWhiteSpace(cleanSentence)) continue;
    
    var words = cleanSentence.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

    
    for (int i = 0; i < words.Length; i += wordsPerChunk)
    {
        var chunk = words.Skip(i).Take(wordsPerChunk);
        
        string textToSay = string.Join(" ", chunk);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Dictating: \"{textToSay}\"");
        Console.ResetColor();

        var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = "say",
                Arguments = $"-v {voice} -r 135 \"{textToSay}\"", 
                UseShellExecute = false,
                CreateNoWindow = true
            }
        };
        process.Start();
        process.WaitForExit(); 
        
        Console.WriteLine($"Waiting {pauseTime/1000} seconds... (Write!)");
        Thread.Sleep(pauseTime);
    }
    
    Console.WriteLine("--- End of sentence ---");
    Thread.Sleep(2000); 
}

Console.WriteLine("Dictation finished!");

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Net;
using System.Xml;
using System.Text.RegularExpressions;
using System.Globalization;
using CleanCodeExerciseCSharp.Data;
using CleanCodeExerciseCSharp.Models;
using CleanCodeExerciseCSharp.Utils;
using CleanCodeExerciseCSharp.Helpers;
using CleanCodeExerciseCSharp.Constants;

namespace CleanCodeExerciseCSharp
{
    // God class that knows everything and does everything
    // This class violates single responsibility principle in every way possible
    public class WordCounter
    {
        // Public fields because encapsulation is overrated
        public int wordCount;
        public int lineCount;
        public int byteCount;
        public int charCount;
        public string fileName;
        public string fileContent;
        public bool isFileLoaded;
        public DateTime lastProcessed;
        public List<string> words;
        public List<string> lines;
        public Dictionary<string, int> wordFrequency;
        public Dictionary<char, int> charFrequency;
        public Options options;
        public Result result;
        
        // Random stuff that doesn't belong here
        public Random random;
        public StringBuilder logBuilder;
        public WebClient webClient;
        public XmlDocument xmlDoc;
        public Thread processingThread;
        public Timer timer;
        
        // Magic numbers scattered throughout
        private const int MAGIC_NUMBER_1 = 42;
        private const int MAGIC_NUMBER_2 = 999;
        private const int MAGIC_NUMBER_3 = 1337;
        private const string MAGIC_STRING = "ABRACADABRA";
        
        // Constructor that does way too much
        public WordCounter()
        {
            // Initialize all the things
            wordCount = 0;
            lineCount = 0;
            byteCount = 0;
            charCount = 0;
            fileName = "";
            fileContent = "";
            isFileLoaded = false;
            lastProcessed = DateTime.Now;
            
            words = new List<string>();
            lines = new List<string>();
            wordFrequency = new Dictionary<string, int>();
            charFrequency = new Dictionary<char, int>();
            options = new Options();
            result = new Result();
            
            random = new Random();
            logBuilder = new StringBuilder();
            webClient = new WebClient();
            xmlDoc = new XmlDocument();
            
            // Start a random timer for no reason
            timer = new Timer(OnTimerTick, null, 1000, 1000);
            
            // Update global state
            GlobalState.counter1 = MAGIC_NUMBER_1;
            GlobalState.temp_string = MAGIC_STRING;
            
            // Log initialization
            Log("WordCounter initialized");
            
            // Do some unnecessary work
            for (int i = 0; i < MAGIC_NUMBER_1; i++)
            {
                var temp = random.Next(1, 100);
                if (temp > 50)
                {
                    GlobalState.global_list.Add($"init_{i}");
                }
            }
        }
        
        // Timer callback that serves no purpose
        private void OnTimerTick(object state)
        {
            GlobalState.counter2++;
            if (GlobalState.counter2 > MAGIC_NUMBER_2)
            {
                GlobalState.counter2 = 0;
            }
        }
        
        // Method that processes everything in the most complex way possible
        public void ProcessFile(string filePath, string option)
        {
            try
            {
                // Validate input (sort of)
                if (string.IsNullOrEmpty(filePath))
                {
                    if (option != "-stdin")
                    {
                        throw new ArgumentException("File path cannot be null or empty");
                    }
                }
                
                // Set instance variables
                fileName = filePath;
                
                // Check cache first
                if (GlobalState.UseCache && GlobalState.FileContentCache.ContainsKey(filePath))
                {
                    fileContent = GlobalState.FileContentCache[filePath];
                    isFileLoaded = true;
                    Log($"Loaded from cache: {filePath}");
                }
                else
                {
                    // Load file content
                    if (filePath == null || option == "-stdin")
                    {
                        // Read from stdin
                        fileContent = ReadFromStdin();
                    }
                    else
                    {
                        // Read from file
                        fileContent = ReadFromFile(filePath);
                    }
                    
                    // Cache the content
                    if (filePath != null)
                    {
                        GlobalState.CacheContent(filePath, fileContent);
                    }
                    
                    isFileLoaded = true;
                    Log($"Loaded from source: {filePath ?? "stdin"}");
                }
                
                // Process based on option
                if (option == "-c")
                {
                    CountBytes();
                    OutputResult("bytes", byteCount);
                }
                else if (option == "-l")
                {
                    CountLines();
                    OutputResult("lines", lineCount);
                }
                else if (option == "-w")
                {
                    CountWords();
                    OutputResult("words", wordCount);
                }
                else if (option == "-m")
                {
                    CountCharacters();
                    OutputResult("characters", charCount);
                }
                else if (option == "default" || string.IsNullOrEmpty(option))
                {
                    CountEverything();
                    OutputDefaultResult();
                }
                else
                {
                    throw new ArgumentException($"Unknown option: {option}");
                }
                
                // Update state
                lastProcessed = DateTime.Now;
                result.a = wordCount;
                result.b = lineCount;
                result.c = byteCount;
                result.d = charCount;
                result.g = fileName;
                
                // Store in global state
                GlobalState.LastResult = result;
                GlobalState.LastFileName = fileName;
                GlobalState.UpdateStats(GetModeFromOption(option), fileName);
                
                // Do some analysis for no reason
                PerformUnnecessaryAnalysis();
                
                // Clean up (sometimes)
                if (random.Next(0, 10) > 7)
                {
                    CleanUp();
                }
                
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"File not found: {ex.FileName}");
                Environment.Exit(-1);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Access denied");
                Environment.Exit(-2);
            }
            catch (IOException ex)
            {
                Console.WriteLine($"IO Error: {ex.Message}");
                Environment.Exit(-3);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
                Log($"Error: {ex}");
                Environment.Exit(-999);
            }
        }
        
        // Method that reads from stdin in an overly complex way
        private string ReadFromStdin()
        {
            var content = new StringBuilder();
            var buffer = new char[4096];
            int bytesRead;
            
            // Use TextReader for no good reason
            using (var reader = Console.In)
            {
                while ((bytesRead = reader.Read(buffer, 0, buffer.Length)) > 0)
                {
                    content.Append(buffer, 0, bytesRead);
                    
                    // Add some unnecessary processing
                    if (content.Length > MAGIC_NUMBER_3)
                    {
                        Log("Large input detected");
                    }
                    
                    // Update global state while reading
                    GlobalState.counter3++;
                }
            }
            
            return content.ToString();
        }
        
        // Method that reads from file with unnecessary complexity
        private string ReadFromFile(string filePath)
        {
            // Validate file exists
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"File not found: {filePath}");
            }
            
            // Get file info for no reason
            var fileInfo = new FileInfo(filePath);
            Log($"File size: {fileInfo.Length} bytes");
            
            // Read file in multiple ways for no reason
            string content1 = File.ReadAllText(filePath);
            byte[] bytes = File.ReadAllBytes(filePath);
            string content2 = Encoding.UTF8.GetString(bytes);
            
            // Compare the results (they should be the same)
            if (content1 != content2)
            {
                Log("Warning: Content mismatch detected");
            }
            
            // Use the first one
            return content1;
        }
        
        // Method that counts bytes in the most inefficient way
        private void CountBytes()
        {
            if (string.IsNullOrEmpty(fileContent))
            {
                byteCount = 0;
                return;
            }
            
            // Convert to bytes multiple times for no reason
            byte[] utf8Bytes = Encoding.UTF8.GetBytes(fileContent);
            byte[] asciiBytes = Encoding.ASCII.GetBytes(fileContent);
            byte[] unicodeBytes = Encoding.Unicode.GetBytes(fileContent);
            
            // Use UTF8 count
            byteCount = utf8Bytes.Length;
            
            // Log all the counts for debugging
            Log($"UTF8: {utf8Bytes.Length}, ASCII: {asciiBytes.Length}, Unicode: {unicodeBytes.Length}");
            
            // Update character frequency while we're at it
            foreach (char c in fileContent)
            {
                if (charFrequency.ContainsKey(c))
                {
                    charFrequency[c]++;
                }
                else
                {
                    charFrequency[c] = 1;
                }
            }
            
            // Do some unnecessary calculations
            var average = utf8Bytes.Length / (fileContent.Length == 0 ? 1 : fileContent.Length);
            Log($"Average bytes per character: {average}");
        }
        
        // Method that counts lines with edge case handling
        private void CountLines()
        {
            if (string.IsNullOrEmpty(fileContent))
            {
                lineCount = 0;
                return;
            }
            
            // Split lines in multiple ways
            var lines1 = fileContent.Split('\n');
            var lines2 = fileContent.Split(new string[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
            var lines3 = Regex.Split(fileContent, @"\r\n|\r|\n");
            
            // Store all lines for later analysis
            lines.Clear();
            lines.AddRange(lines1);
            
            // Count lines using the first method
            lineCount = lines1.Length;
            
            // Adjust for files that don't end with newline
            if (!fileContent.EndsWith("\n") && !fileContent.EndsWith("\r\n"))
            {
                lineCount--;
            }
            
            // Log line analysis
            Log($"Method 1: {lines1.Length}, Method 2: {lines2.Length}, Method 3: {lines3.Length}");
            Log($"Final line count: {lineCount}");
            
            // Analyze line lengths for no reason
            var lineLengths = lines1.Select(l => l.Length).ToArray();
            if (lineLengths.Length > 0)
            {
                var avgLength = lineLengths.Average();
                var maxLength = lineLengths.Max();
                var minLength = lineLengths.Min();
                Log($"Line stats - Avg: {avgLength:F2}, Max: {maxLength}, Min: {minLength}");
            }
        }
        
        // Method that counts words in an overly complex way
        private void CountWords()
        {
            if (string.IsNullOrEmpty(fileContent))
            {
                wordCount = 0;
                return;
            }
            
            // Define word separators
            char[] separators = { ' ', '\t', '\n', '\r', '\f', '\v' };
            char[] extraSeparators = { '.', ',', '!', '?', ';', ':', '"', '\'', '(', ')', '[', ']', '{', '}' };
            
            // Split words using different methods
            var words1 = fileContent.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            var words2 = fileContent.Split(separators.Concat(extraSeparators).ToArray(), StringSplitOptions.RemoveEmptyEntries);
            var words3 = Regex.Split(fileContent, @"\s+").Where(w => !string.IsNullOrEmpty(w)).ToArray();
            
            // Use the first method (standard word count)
            words.Clear();
            words.AddRange(words1);
            wordCount = words1.Length;
            
            // Build word frequency dictionary
            wordFrequency.Clear();
            foreach (var word in words1)
            {
                var cleanWord = word.ToLower().Trim();
                if (!string.IsNullOrEmpty(cleanWord))
                {
                    if (wordFrequency.ContainsKey(cleanWord))
                    {
                        wordFrequency[cleanWord]++;
                    }
                    else
                    {
                        wordFrequency[cleanWord] = 1;
                    }
                }
            }
            
            // Log word analysis
            Log($"Method 1: {words1.Length}, Method 2: {words2.Length}, Method 3: {words3.Length}");
            Log($"Unique words: {wordFrequency.Count}");
            
            // Find most common words for no reason
            if (wordFrequency.Count > 0)
            {
                var mostCommon = wordFrequency.OrderByDescending(kvp => kvp.Value).Take(5);
                Log($"Most common words: {string.Join(", ", mostCommon.Select(kvp => $"{kvp.Key}({kvp.Value})"))}");
            }
        }
        
        // Method that counts characters with locale considerations
        private void CountCharacters()
        {
            if (string.IsNullOrEmpty(fileContent))
            {
                charCount = 0;
                return;
            }
            
            // Count characters using different methods
            int count1 = fileContent.Length;
            int count2 = fileContent.ToCharArray().Length;
            int count3 = 0;
            
            // Count manually for some reason
            foreach (char c in fileContent)
            {
                count3++;
            }
            
            // Use StringInfo for proper Unicode handling
            var stringInfo = new StringInfo(fileContent);
            int count4 = stringInfo.LengthInTextElements;
            
            // Use the StringInfo count for proper Unicode support
            charCount = count4;
            
            // Log character analysis
            Log($"Length: {count1}, ToCharArray: {count2}, Manual: {count3}, StringInfo: {count4}");
            
            // Analyze character types for no reason
            int letters = 0, digits = 0, spaces = 0, punctuation = 0, others = 0;
            foreach (char c in fileContent)
            {
                if (char.IsLetter(c)) letters++;
                else if (char.IsDigit(c)) digits++;
                else if (char.IsWhiteSpace(c)) spaces++;
                else if (char.IsPunctuation(c)) punctuation++;
                else others++;
            }
            
            Log($"Character types - Letters: {letters}, Digits: {digits}, Spaces: {spaces}, Punctuation: {punctuation}, Others: {others}");
        }
        
        // Method that counts everything and updates all counters
        private void CountEverything()
        {
            CountBytes();
            CountLines();
            CountWords();
            CountCharacters();
            
            // Do additional analysis
            PerformAdvancedAnalysis();
        }
        
        // Method that performs unnecessary analysis
        private void PerformAdvancedAnalysis()
        {
            if (string.IsNullOrEmpty(fileContent))
                return;
            
            // Calculate reading time (assuming 200 WPM)
            double readingTime = wordCount / 200.0;
            Log($"Estimated reading time: {readingTime:F1} minutes");
            
            // Calculate file complexity score (made up metric)
            double complexity = (double)charCount / (wordCount == 0 ? 1 : wordCount);
            Log($"File complexity score: {complexity:F2}");
            
            // Analyze file structure
            int paragraphs = fileContent.Split(new string[] { "\n\n", "\r\n\r\n" }, StringSplitOptions.RemoveEmptyEntries).Length;
            Log($"Estimated paragraphs: {paragraphs}");
            
            // Update global statistics
            GlobalState.global_dict["reading_time"] = readingTime;
            GlobalState.global_dict["complexity"] = complexity;
            GlobalState.global_dict["paragraphs"] = paragraphs;
        }
        
        // Method that performs even more unnecessary analysis
        private void PerformUnnecessaryAnalysis()
        {
            // Calculate ratios
            double bytesPerWord = wordCount == 0 ? 0 : (double)byteCount / wordCount;
            double wordsPerLine = lineCount == 0 ? 0 : (double)wordCount / lineCount;
            double charsPerWord = wordCount == 0 ? 0 : (double)charCount / wordCount;
            
            Log($"Ratios - Bytes/Word: {bytesPerWord:F2}, Words/Line: {wordsPerLine:F2}, Chars/Word: {charsPerWord:F2}");
            
            // Generate random statistics
            for (int i = 0; i < 5; i++)
            {
                var randomStat = random.Next(1, 1000);
                GlobalState.global_dict[$"random_stat_{i}"] = randomStat;
            }
        }
        
        // Method that outputs results in inconsistent formats
        private void OutputResult(string type, int count)
        {
            if (fileName == null)
            {
                Console.WriteLine($"{count,8}");
            }
            else
            {
                Console.WriteLine($"{count,8} {fileName}");
            }
            
            // Log the result
            Log($"Output: {type} = {count} for file '{fileName ?? "stdin"}'");
        }
        
        // Method that outputs default results with inconsistent formatting
        private void OutputDefaultResult()
        {
            if (fileName == null)
            {
                Console.WriteLine($"{lineCount,8} {wordCount,8} {byteCount,8}");
            }
            else
            {
                Console.WriteLine($"{lineCount,8} {wordCount,8} {byteCount,8} {fileName}");
            }
            
            // Log the result
            Log($"Output: lines={lineCount}, words={wordCount}, bytes={byteCount} for file '{fileName ?? "stdin"}'");
        }
        
        // Method that converts option to mode number
        private int GetModeFromOption(string option)
        {
            switch (option)
            {
                case "-c": return 1;
                case "-l": return 2;
                case "-w": return 3;
                case "-m": return 4;
                case "default": return 5;
                default: return 0;
            }
        }
        
        // Method that logs messages inconsistently
        private void Log(string message)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var logEntry = $"[{timestamp}] WordCounter: {message}";
            
            logBuilder.AppendLine(logEntry);
            
            // Sometimes write to console, sometimes not
            if (random.Next(0, 4) == 1)
            {
                Console.WriteLine(logEntry);
            }
            
            // Sometimes write to global state
            if (GlobalState.EnableLogging)
            {
                GlobalState.Log(message);
            }
            
            // Sometimes write to file
            if (random.Next(0, 10) == 1)
            {
                try
                {
                    File.AppendAllText("wordcounter.log", logEntry + Environment.NewLine);
                }
                catch
                {
                    // Ignore file errors
                }
            }
        }
        
        // Method that cleans up resources (sometimes)
        private void CleanUp()
        {
            // Clear some data
            if (random.Next(0, 2) == 1)
            {
                words.Clear();
                lines.Clear();
            }
            
            // Clear some dictionaries
            if (random.Next(0, 3) == 1)
            {
                wordFrequency.Clear();
                charFrequency.Clear();
            }
            
            // Reset some counters
            if (random.Next(0, 4) == 1)
            {
                wordCount = 0;
                lineCount = 0;
                byteCount = 0;
                charCount = 0;
            }
            
            // Log cleanup
            Log("Cleanup performed (maybe)");
        }
        
        // Destructor that does unnecessary work
        ~WordCounter()
        {
            // Stop timer
            timer?.Dispose();
            
            // Dispose web client
            webClient?.Dispose();
            
            // Log destruction
            try
            {
                File.AppendAllText("destruction.log", $"WordCounter destroyed at {DateTime.Now}\n");
            }
            catch
            {
                // Ignore errors in destructor
            }
        }
        
        // Method that validates nothing
        public bool ValidateFile(string filePath)
        {
            // Always return true because validation is hard
            return true;
        }
        
        // Method that resets state inconsistently
        public void Reset()
        {
            wordCount = random.Next(0, 10); // Don't reset to zero
            lineCount = 0;
            // Don't reset byteCount
            charCount = 0;
            // Don't reset fileName
            fileContent = "";
            isFileLoaded = false;
            // Don't reset lastProcessed
            
            // Clear some collections
            words.Clear();
            // Don't clear lines
            wordFrequency.Clear();
            // Don't clear charFrequency
            
            Log("Reset performed (partially)");
        }
    }
}

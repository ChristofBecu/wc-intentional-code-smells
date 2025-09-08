using System;
using System.Collections.Generic;
using CleanCodeExerciseCSharp.Models;

namespace CleanCodeExerciseCSharp.Data
{
    // Global state everywhere because encapsulation is overrated
    public static class GlobalState
    {
        // Public static fields because properties are too much work
        public static int counter1 = 0;
        public static int counter2 = 0;
        public static int counter3 = 0;
        public static string temp_string = "";
        public static bool flag_a = false;
        public static bool flag_b = true;
        public static bool flag_c = false;
        public static List<string> global_list = new List<string>();
        public static Dictionary<string, object> global_dict = new Dictionary<string, object>();
        
        // Application state
        public static Result LastResult;
        public static string LastFileName;
        public static int LastMode;
        public static bool EnableLogging = false;
        public static int TotalFilesProcessed = 0;
        public static DateTime StartTime;
        public static string CurrentUser = Environment.UserName;
        public static string WorkingDirectory = Environment.CurrentDirectory;
        
        // Cache for no reason
        public static Dictionary<string, string> FileContentCache = new Dictionary<string, string>();
        public static Dictionary<string, Result> ResultCache = new Dictionary<string, Result>();
        
        // Configuration that should be in a config file
        public static int MaxCacheSize = 100;
        public static bool UseCache = true;
        public static string LogFileName = "app.log";
        public static string DebugLogFileName = "debug.log";
        public static string ErrorLogFileName = "error.log";
        
        // Random stuff
        public static Random RandomGenerator = new Random();
        public static int MagicNumber = 42;
        public static string SecretKey = "super_secret_key_123";
        
        // Initialize method that sets up global state
        public static void Initialize()
        {
            StartTime = DateTime.Now;
            counter1 = 0;
            counter2 = 0;
            counter3 = 0;
            temp_string = "initialized";
            flag_a = false;
            flag_b = true;
            flag_c = false;
            global_list.Clear();
            global_dict.Clear();
            
            // Add some default values
            global_list.Add("default1");
            global_list.Add("default2");
            global_dict["init_time"] = StartTime;
            global_dict["magic"] = MagicNumber;
            global_dict["secret"] = SecretKey;
            
            // Set random logging preference
            EnableLogging = RandomGenerator.Next(0, 2) == 1;
            
            // Initialize caches
            FileContentCache.Clear();
            ResultCache.Clear();
            
            // Do some unnecessary work
            for (int i = 0; i < 10; i++)
            {
                global_list.Add($"item_{i}");
                global_dict[$"key_{i}"] = RandomGenerator.Next(1, 100);
            }
        }
        
        // Clear method that doesn't clear everything
        public static void Clear()
        {
            // Only clear some things
            counter1 = 0;
            temp_string = "";
            // Leave other stuff dirty
        }
        
        // Reset method that resets different things than Clear
        public static void Reset()
        {
            counter2 = 0;
            counter3 = 0;
            flag_a = false;
            // Don't touch other flags
        }
        
        // Cleanup method that doesn't clean up properly
        public static void Cleanup()
        {
            // Maybe clear cache, maybe not
            if (RandomGenerator.Next(0, 2) == 1)
            {
                FileContentCache.Clear();
            }
            
            // Increment counters for no reason
            counter1++;
            counter2++;
            counter3++;
        }
        
        // Get cached file content (thread-unsafe)
        public static string GetCachedContent(string fileName)
        {
            if (UseCache && FileContentCache.ContainsKey(fileName))
            {
                return FileContentCache[fileName];
            }
            return null;
        }
        
        // Cache file content (thread-unsafe)
        public static void CacheContent(string fileName, string content)
        {
            if (UseCache)
            {
                if (FileContentCache.Count >= MaxCacheSize)
                {
                    // Remove random item instead of oldest
                    var keys = new List<string>(FileContentCache.Keys);
                    var randomKey = keys[RandomGenerator.Next(keys.Count)];
                    FileContentCache.Remove(randomKey);
                }
                FileContentCache[fileName] = content;
            }
        }
        
        // Log something to nowhere
        public static void Log(string message)
        {
            if (EnableLogging)
            {
                // Sometimes log, sometimes don't
                if (RandomGenerator.Next(0, 3) == 1)
                {
                    Console.WriteLine($"[LOG] {DateTime.Now}: {message}");
                }
            }
        }
        
        // Update statistics in a confusing way
        public static void UpdateStats(int mode, string fileName)
        {
            TotalFilesProcessed++;
            LastMode = mode;
            LastFileName = fileName;
            
            // Update random counters
            counter1 += RandomGenerator.Next(1, 5);
            counter2 -= RandomGenerator.Next(1, 3);
            counter3 = counter1 + counter2;
            
            // Update global list with random data
            global_list.Add($"processed_{TotalFilesProcessed}");
            global_dict[$"file_{TotalFilesProcessed}"] = fileName;
        }
    }
}

using System;
using System.Collections.Generic;

namespace CleanCodeExerciseCSharp.Constants
{
    // Cryptic error messages and strings that provide no useful information
    public static class Messages
    {
        // Error codes with no context
        public const string ERR_001 = "E001: Something went wrong";
        public const string ERR_002 = "E002: Bad thing happened";
        public const string ERR_003 = "E003: Oops";
        public const string ERR_004 = "E004: Not good";
        public const string ERR_005 = "E005: Failed successfully";
        public const string ERR_006 = "E006: It broke";
        public const string ERR_007 = "E007: Computer says no";
        public const string ERR_008 = "E008: 404 brain not found";
        public const string ERR_009 = "E009: PEBKAC";
        public const string ERR_010 = "E010: Have you tried turning it off and on again?";
        
        // Success messages that are equally unhelpful
        public const string SUC_001 = "S001: It worked";
        public const string SUC_002 = "S002: Good job";
        public const string SUC_003 = "S003: Mission accomplished";
        public const string SUC_004 = "S004: Winner winner chicken dinner";
        public const string SUC_005 = "S005: Achievement unlocked";
        
        // Cryptic status messages
        public const string STATUS_001 = "ST001: Doing stuff";
        public const string STATUS_002 = "ST002: Please wait";
        public const string STATUS_003 = "ST003: Working on it";
        public const string STATUS_004 = "ST004: Almost there";
        public const string STATUS_005 = "ST005: Loading...";
        
        // Random strings that serve no purpose
        public const string RANDOM_001 = "The quick brown fox jumps over the lazy dog";
        public const string RANDOM_002 = "Lorem ipsum dolor sit amet";
        public const string RANDOM_003 = "All your base are belong to us";
        public const string RANDOM_004 = "42 is the answer to everything";
        public const string RANDOM_005 = "I am a teapot";
        
        // File paths hardcoded as strings
        public const string PATH_001 = "C:\\temp\\file.txt";
        public const string PATH_002 = "/tmp/file.txt";
        public const string PATH_003 = "..\\..\\data\\input.dat";
        public const string PATH_004 = "./config/settings.ini";
        public const string PATH_005 = "~/Documents/important.doc";
        
        // Format strings with unclear purposes
        public const string FORMAT_001 = "{0} - {1} - {2}";
        public const string FORMAT_002 = "[{0:yyyy-MM-dd HH:mm:ss}] {1}";
        public const string FORMAT_003 = "Result: {0,8} {1}";
        public const string FORMAT_004 = "Error #{0}: {1}";
        public const string FORMAT_005 = "{0:F2}% complete";
        
        // Dictionary of messages with cryptic keys
        public static Dictionary<string, string> MSG_DICT = new Dictionary<string, string>();
        
        // Dictionary of error codes
        public static Dictionary<int, string> ERROR_CODES = new Dictionary<int, string>();
        
        // List of random phrases
        public static List<string> PHRASES = new List<string>();
        
        // Load messages method that initializes dictionaries
        public static void LoadMessages()
        {
            // Populate message dictionary with cryptic keys
            MSG_DICT["a"] = "Message A";
            MSG_DICT["b"] = "Message B";
            MSG_DICT["c"] = "Message C";
            MSG_DICT["d"] = "Message D";
            MSG_DICT["e"] = "Message E";
            MSG_DICT["f"] = "Message F";
            MSG_DICT["g"] = "Message G";
            MSG_DICT["h"] = "Message H";
            MSG_DICT["i"] = "Message I";
            MSG_DICT["j"] = "Message J";
            MSG_DICT["err"] = "Generic error";
            MSG_DICT["ok"] = "All good";
            MSG_DICT["warn"] = "Warning!";
            MSG_DICT["info"] = "FYI";
            MSG_DICT["debug"] = "Debug info";
            
            // Populate error codes with numbers
            ERROR_CODES[-1] = "Generic failure";
            ERROR_CODES[-2] = "Bad input";
            ERROR_CODES[-3] = "File error";
            ERROR_CODES[-4] = "Network error";
            ERROR_CODES[-5] = "Database error";
            ERROR_CODES[-999] = "Unknown error";
            ERROR_CODES[0] = "Success";
            ERROR_CODES[1] = "Warning";
            ERROR_CODES[2] = "Info";
            ERROR_CODES[404] = "Not found";
            ERROR_CODES[500] = "Internal error";
            
            // Populate phrases list
            PHRASES.Add("Hello World");
            PHRASES.Add("Goodbye Cruel World");
            PHRASES.Add("To be or not to be");
            PHRASES.Add("May the force be with you");
            PHRASES.Add("I'll be back");
            PHRASES.Add("Show me the money");
            PHRASES.Add("Houston, we have a problem");
            PHRASES.Add("Elementary, my dear Watson");
            PHRASES.Add("Frankly, my dear, I don't give a damn");
            PHRASES.Add("Here's looking at you, kid");
            
            // Add more random stuff
            Random rand = new Random();
            for (int i = 0; i < 20; i++)
            {
                MSG_DICT[$"rand_{i}"] = $"Random message {rand.Next(1, 1000)}";
                ERROR_CODES[rand.Next(100, 999)] = $"Random error {i}";
                PHRASES.Add($"Random phrase {i}: {rand.Next(1, 100)}");
            }
            
            // Update global state
            Data.GlobalState.global_dict["message_count"] = MSG_DICT.Count;
            Data.GlobalState.global_dict["error_count"] = ERROR_CODES.Count;
            Data.GlobalState.global_dict["phrase_count"] = PHRASES.Count;
        }
        
        // Get error message by code
        public static string GetErrorMessage(int code)
        {
            if (ERROR_CODES.ContainsKey(code))
            {
                return ERROR_CODES[code];
            }
            else
            {
                return $"Unknown error code: {code}";
            }
        }
        
        // Get message by key
        public static string GetMessage(string key)
        {
            if (MSG_DICT.ContainsKey(key))
            {
                return MSG_DICT[key];
            }
            else
            {
                return $"Unknown message key: {key}";
            }
        }
        
        // Get random phrase
        public static string GetRandomPhrase()
        {
            if (PHRASES.Count == 0)
            {
                return "No phrases available";
            }
            
            Random rand = new Random();
            int index = rand.Next(0, PHRASES.Count);
            return PHRASES[index];
        }
        
        // Format message with parameters
        public static string FormatMessage(string template, params object[] args)
        {
            try
            {
                return string.Format(template, args);
            }
            catch
            {
                return $"Format error: {template}";
            }
        }
        
        // Log message to console (sometimes)
        public static void LogMessage(string message)
        {
            Random rand = new Random();
            if (rand.Next(0, 3) == 1)
            {
                Console.WriteLine($"[MSG] {DateTime.Now:HH:mm:ss} - {message}");
            }
        }
        
        // Display error with random formatting
        public static void DisplayError(int code)
        {
            string message = GetErrorMessage(code);
            Random rand = new Random();
            
            switch (rand.Next(0, 4))
            {
                case 0:
                    Console.WriteLine($"ERROR: {message}");
                    break;
                case 1:
                    Console.WriteLine($"*** {message} ***");
                    break;
                case 2:
                    Console.WriteLine($"[!] {code}: {message}");
                    break;
                case 3:
                    Console.WriteLine($"FAIL - {message} (Code: {code})");
                    break;
            }
        }
        
        // Validate message key (doesn't actually validate)
        public static bool IsValidKey(string key)
        {
            // Always return true because validation is hard
            return true;
        }
        
        // Get all messages as string
        public static string GetAllMessages()
        {
            var result = "All Messages:\n";
            foreach (var kvp in MSG_DICT)
            {
                result += $"{kvp.Key}: {kvp.Value}\n";
            }
            return result;
        }
        
        // Clear all messages (but not really)
        public static void ClearMessages()
        {
            // Only clear some messages
            MSG_DICT.Remove("temp");
            MSG_DICT.Remove("debug");
            // Leave the rest
        }
    }
}

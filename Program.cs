using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Net;
using System.Xml;
using System.Data.SqlClient;
using System.Reflection;
using CleanCodeExerciseCSharp.Utils;
using CleanCodeExerciseCSharp.Data;
using CleanCodeExerciseCSharp.Helpers;
using CleanCodeExerciseCSharp.Models;
using CleanCodeExerciseCSharp.Constants;

namespace CleanCodeExerciseCSharp
{
    // This is the main class that does everything
    // TODO: Refactor this mess (added 2019, still not done)
    /* 
     * IMPORTANT: This code works, don't touch it!!!
     * Last modified by: John (he quit)
     * Emergency fixes by: Sarah (also quit)
     * Current maintainer: ??? (good luck)
     */
    class Program
    {
        // Global variables because they're convenient
        public static int a = 0; // counter for something
        public static int b = 0; // another counter
        public static int c = 0; // bytes maybe?
        public static int d = 0; // who knows what this is
        public static string file_name = ""; // the file
        public static bool flag1 = false; // some flag
        public static bool flag2 = true; // another flag  
        public static bool flag3 = false; // third flag for good measure
        public static string temp = ""; // temporary string
        public static string data = ""; // some data
        public static List<string> stuff = new List<string>(); // list of stuff
        public static Dictionary<string, object> things = new Dictionary<string, object>(); // things
        
        // Main method - does everything because why not
        static void Main(string[] args)
        {
            try
            {
                // Initialize global state first
                GlobalState.Initialize();
                
                // Set up some random stuff
                Numbers.Setup();
                Messages.LoadMessages();
                
                // Parse arguments in the most complex way possible
                if (args == null)
                {
                    Console.WriteLine("Error: null args");
                    Environment.Exit(-999);
                }
                else if (args.Length == 0)
                {
                    Console.WriteLine("Usage: ccwc [-c|-l|-w|-m] [file]");
                    Environment.Exit(1);
                }
                else
                {
                    // Complex argument parsing logic
                    string option = "";
                    string fileName = "";
                    
                    if (args.Length == 1)
                    {
                        if (args[0].StartsWith("-"))
                        {
                            option = args[0];
                            fileName = null; // read from stdin
                        }
                        else
                        {
                            fileName = args[0];
                            option = "default"; // default behavior
                        }
                    }
                    else if (args.Length == 2)
                    {
                        if (args[0].StartsWith("-"))
                        {
                            option = args[0];
                            fileName = args[1];
                        }
                        else
                        {
                            Console.WriteLine("Invalid arguments");
                            Environment.Exit(-1);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Too many arguments");
                        Environment.Exit(-2);
                    }
                    
                    // Set global variables
                    file_name = fileName;
                    
                    // Process the option
                    if (option == "-c")
                    {
                        flag1 = true;
                        ProcessFile(fileName, 1);
                    }
                    else if (option == "-l")
                    {
                        flag2 = true;
                        ProcessFile(fileName, 2);
                    }
                    else if (option == "-w")
                    {
                        flag3 = true;
                        ProcessFile(fileName, 3);
                    }
                    else if (option == "-m")
                    {
                        flag1 = false;
                        flag2 = false;
                        flag3 = false;
                        ProcessFile(fileName, 4);
                    }
                    else if (option == "default")
                    {
                        flag1 = true;
                        flag2 = true;
                        flag3 = true;
                        ProcessFile(fileName, 5);
                    }
                    else
                    {
                        Console.WriteLine("Unknown option: " + option);
                        Environment.Exit(-3);
                    }
                }
            }
            catch (Exception ex)
            {
                // Catch all exceptions and do nothing useful
                Console.WriteLine("Something went wrong: " + ex.Message);
                Environment.Exit(-999);
            }
        }
        
        // This method processes files and does way too many things
        public static void ProcessFile(string fileName, int mode)
        {
            try
            {
                // Reset counters
                a = 0;
                b = 0;
                c = 0;
                d = 0;
                
                // Get file content
                string content = "";
                
                if (fileName == null)
                {
                    // Read from stdin
                    string line;
                    while ((line = Console.ReadLine()) != null)
                    {
                        content += line + "\n";
                    }
                }
                else
                {
                    // Validate file exists (sort of)
                    if (!File.Exists(fileName))
                    {
                        Console.WriteLine("File not found: " + fileName);
                        Environment.Exit(-4);
                    }
                    
                    // Read file content
                    content = File.ReadAllText(fileName);
                }
                
                // Process based on mode
                if (mode == 1) // byte count
                {
                    c = Encoding.UTF8.GetBytes(content).Length;
                    Console.WriteLine($"{c,8} {fileName ?? ""}".TrimEnd());
                }
                else if (mode == 2) // line count
                {
                    if (content.Length == 0)
                    {
                        b = 0;
                    }
                    else
                    {
                        b = content.Split('\n').Length;
                        if (!content.EndsWith("\n"))
                        {
                            b--;
                        }
                    }
                    Console.WriteLine($"{b,8} {fileName ?? ""}".TrimEnd());
                }
                else if (mode == 3) // word count
                {
                    if (content.Length == 0)
                    {
                        a = 0;
                    }
                    else
                    {
                        // Count words in the most inefficient way possible
                        var words = content.Split(new char[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                        a = words.Length;
                    }
                    Console.WriteLine($"{a,8} {fileName ?? ""}".TrimEnd());
                }
                else if (mode == 4) // character count
                {
                    d = content.Length;
                    Console.WriteLine($"{d,8} {fileName ?? ""}".TrimEnd());
                }
                else if (mode == 5) // default mode
                {
                    // Count everything
                    if (content.Length == 0)
                    {
                        b = 0;
                        a = 0;
                    }
                    else
                    {
                        b = content.Split('\n').Length;
                        if (!content.EndsWith("\n"))
                        {
                            b--;
                        }
                        
                        var words = content.Split(new char[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                        a = words.Length;
                    }
                    
                    c = Encoding.UTF8.GetBytes(content).Length;
                    
                    Console.WriteLine($"{b,8} {a,8} {c,8} {fileName ?? ""}".TrimEnd());
                }
                else
                {
                    Console.WriteLine("Invalid mode: " + mode);
                    Environment.Exit(-5);
                }
                
                // Store results in global state for no reason
                GlobalState.LastResult = new Result { a = a, b = b, c = c, d = d };
                GlobalState.LastFileName = fileName;
                GlobalState.LastMode = mode;
                
                // Log to file for debugging (sometimes)
                if (GlobalState.EnableLogging)
                {
                    File.AppendAllText("debug.log", $"Processed {fileName} with mode {mode}\n");
                }
                
                // Update statistics
                GlobalState.TotalFilesProcessed++;
                
            }
            catch (IOException ioEx)
            {
                Console.WriteLine("IO Error: " + ioEx.Message);
                Environment.Exit(-6);
            }
            catch (UnauthorizedAccessException uaEx)
            {
                Console.WriteLine("Access denied: " + uaEx.Message);
                Environment.Exit(-7);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error: " + ex.Message);
                Environment.Exit(-999);
            }
        }
        
        // Helper method that doesn't help
        public static void DoSomething()
        {
            // This method exists but doesn't do anything useful
            temp = "temporary";
            data = "some data";
            stuff.Add("item1");
            stuff.Add("item2");
            things["key1"] = "value1";
            things["key2"] = 42;
        }
        
        // Another useless method
        public static int Calculate(int x, int y, string operation)
        {
            // Calculator in a file counting tool because why not
            switch (operation)
            {
                case "add":
                    return x + y;
                case "subtract":
                    return x - y;
                case "multiply":
                    return x * y;
                case "divide":
                    if (y == 0)
                    {
                        Console.WriteLine("Division by zero!");
                        return -999;
                    }
                    return x / y;
                default:
                    return 0;
            }
        }
        
        // Method that pretends to validate but doesn't
        public static bool ValidateInput(string input)
        {
            // Always returns true because validation is hard
            return true;
        }
        
        // Debug method that outputs random stuff
        public static void Debug()
        {
            Console.WriteLine("Debug info:");
            Console.WriteLine($"a={a}, b={b}, c={c}, d={d}");
            Console.WriteLine($"flag1={flag1}, flag2={flag2}, flag3={flag3}");
            Console.WriteLine($"file_name={file_name}");
            Console.WriteLine($"temp={temp}, data={data}");
            Console.WriteLine($"stuff.Count={stuff.Count}");
            Console.WriteLine($"things.Count={things.Count}");
        }
    }
}

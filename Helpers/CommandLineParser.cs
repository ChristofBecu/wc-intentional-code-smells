using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using CleanCodeExerciseCSharp.Data;
using CleanCodeExerciseCSharp.Models;
using CleanCodeExerciseCSharp.Constants;

namespace CleanCodeExerciseCSharp.Helpers
{
    // Command line parser that makes simple things complex
    public static class CommandLineParser
    {
        // Public static variables because why not
        public static string[] rawArgs;
        public static List<string> parsedArgs;
        public static Dictionary<string, object> argDict;
        public static Options globalOptions;
        public static bool isInitialized = false;
        public static int parseCount = 0;
        public static DateTime lastParsed;
        public static StringBuilder logBuilder;
        
        // Initialize parser with unnecessary complexity
        public static void Initialize()
        {
            rawArgs = new string[0];
            parsedArgs = new List<string>();
            argDict = new Dictionary<string, object>();
            globalOptions = new Options();
            isInitialized = true;
            parseCount = 0;
            lastParsed = DateTime.MinValue;
            logBuilder = new StringBuilder();
            
            // Update global state
            GlobalState.temp_string = "parser_initialized";
            GlobalState.flag_a = true;
            
            Log("CommandLineParser initialized");
        }
        
        // Main parsing method with excessive complexity and deep nesting
        public static Options ParseArguments(string[] args)
        {
            try
            {
                // Initialize if not already done
                if (!isInitialized)
                {
                    Initialize();
                }
                
                // Increment parse count
                parseCount++;
                lastParsed = DateTime.Now;
                
                // Validate input
                if (args == null)
                {
                    Log("ERROR: Null arguments passed to parser");
                    throw new ArgumentNullException(nameof(args), Messages.ERR_001);
                }
                
                if (args.Length == 0)
                {
                    Log("WARNING: Empty arguments array");
                    var emptyOptions = new Options();
                    emptyOptions.X = "empty";
                    emptyOptions.A = false;
                    return emptyOptions;
                }
                
                // Store raw arguments
                rawArgs = new string[args.Length];
                Array.Copy(args, rawArgs, args.Length);
                
                // Clear previous parsed data
                parsedArgs.Clear();
                argDict.Clear();
                
                // Create new options object
                var options = new Options();
                
                // Parse arguments with excessive branching
                for (int i = 0; i < args.Length; i++)
                {
                    string arg = args[i];
                    
                    if (string.IsNullOrEmpty(arg))
                    {
                        Log($"WARNING: Empty argument at index {i}");
                        continue;
                    }
                    
                    // Trim whitespace in multiple ways
                    arg = arg.Trim();
                    arg = arg.Trim(' ', '\t', '\n', '\r');
                    arg = Regex.Replace(arg, @"\s+", " ");
                    
                    // Add to parsed args
                    parsedArgs.Add(arg);
                    
                    if (arg.StartsWith("-"))
                    {
                        // Handle options
                        if (arg.Length < 2)
                        {
                            Log($"ERROR: Invalid option format: {arg}");
                            throw new ArgumentException($"Invalid option: {arg}");
                        }
                        
                        string option = arg.Substring(1);
                        
                        // Handle different option formats
                        if (option.Length == 1)
                        {
                            // Single character options
                            char optChar = option[0];
                            
                            switch (optChar)
                            {
                                case 'c':
                                    options.A = true; // bytes
                                    options.B = false;
                                    options.C = false;
                                    options.D = false;
                                    options.X = "bytes";
                                    options.N1 = Numbers.N1;
                                    argDict["mode"] = "bytes";
                                    argDict["option"] = "-c";
                                    Log("Parsed option: -c (bytes)");
                                    break;
                                    
                                case 'l':
                                    options.A = false;
                                    options.B = true; // lines
                                    options.C = false;
                                    options.D = false;
                                    options.X = "lines";
                                    options.N1 = Numbers.N2;
                                    argDict["mode"] = "lines";
                                    argDict["option"] = "-l";
                                    Log("Parsed option: -l (lines)");
                                    break;
                                    
                                case 'w':
                                    options.A = false;
                                    options.B = false;
                                    options.C = true; // words
                                    options.D = false;
                                    options.X = "words";
                                    options.N1 = Numbers.N3;
                                    argDict["mode"] = "words";
                                    argDict["option"] = "-w";
                                    Log("Parsed option: -w (words)");
                                    break;
                                    
                                case 'm':
                                    options.A = false;
                                    options.B = false;
                                    options.C = false;
                                    options.D = true; // characters
                                    options.X = "characters";
                                    options.N1 = Numbers.N4;
                                    argDict["mode"] = "characters";
                                    argDict["option"] = "-m";
                                    Log("Parsed option: -m (characters)");
                                    break;
                                    
                                case 'h':
                                case '?':
                                    options.E = true; // help
                                    options.X = "help";
                                    argDict["mode"] = "help";
                                    argDict["option"] = arg;
                                    Log("Parsed option: help");
                                    break;
                                    
                                case 'v':
                                    options.F = true; // version
                                    options.X = "version";
                                    argDict["mode"] = "version";
                                    argDict["option"] = "-v";
                                    Log("Parsed option: -v (version)");
                                    break;
                                    
                                case 'd':
                                    options.G = true; // debug
                                    options.X = "debug";
                                    argDict["debug"] = true;
                                    Log("Parsed option: -d (debug)");
                                    break;
                                    
                                default:
                                    Log($"ERROR: Unknown option: -{optChar}");
                                    throw new ArgumentException($"Unknown option: -{optChar}");
                            }
                        }
                        else
                        {
                            // Multi-character options
                            switch (option.ToLower())
                            {
                                case "help":
                                    options.E = true;
                                    options.X = "help";
                                    argDict["mode"] = "help";
                                    argDict["option"] = "--help";
                                    Log("Parsed option: --help");
                                    break;
                                    
                                case "version":
                                    options.F = true;
                                    options.X = "version";
                                    argDict["mode"] = "version";
                                    argDict["option"] = "--version";
                                    Log("Parsed option: --version");
                                    break;
                                    
                                case "debug":
                                    options.G = true;
                                    options.X = "debug";
                                    argDict["debug"] = true;
                                    Log("Parsed option: --debug");
                                    break;
                                    
                                case "bytes":
                                    options.A = true;
                                    options.X = "bytes";
                                    argDict["mode"] = "bytes";
                                    argDict["option"] = "--bytes";
                                    Log("Parsed option: --bytes");
                                    break;
                                    
                                case "lines":
                                    options.B = true;
                                    options.X = "lines";
                                    argDict["mode"] = "lines";
                                    argDict["option"] = "--lines";
                                    Log("Parsed option: --lines");
                                    break;
                                    
                                case "words":
                                    options.C = true;
                                    options.X = "words";
                                    argDict["mode"] = "words";
                                    argDict["option"] = "--words";
                                    Log("Parsed option: --words");
                                    break;
                                    
                                case "chars":
                                case "characters":
                                    options.D = true;
                                    options.X = "characters";
                                    argDict["mode"] = "characters";
                                    argDict["option"] = "--characters";
                                    Log("Parsed option: --characters");
                                    break;
                                    
                                default:
                                    Log($"ERROR: Unknown long option: --{option}");
                                    throw new ArgumentException($"Unknown option: --{option}");
                            }
                        }
                    }
                    else
                    {
                        // Handle file arguments
                        if (string.IsNullOrEmpty(options.Y))
                        {
                            options.Y = arg; // First filename
                            argDict["filename"] = arg;
                            argDict["file1"] = arg;
                            Log($"Parsed filename: {arg}");
                        }
                        else if (string.IsNullOrEmpty(options.Z))
                        {
                            options.Z = arg; // Second filename (if any)
                            argDict["filename2"] = arg;
                            argDict["file2"] = arg;
                            Log($"Parsed second filename: {arg}");
                        }
                        else
                        {
                            // Too many filenames
                            Log($"WARNING: Extra filename ignored: {arg}");
                            if (!argDict.ContainsKey("extra_files"))
                            {
                                argDict["extra_files"] = new List<string>();
                            }
                            ((List<string>)argDict["extra_files"]).Add(arg);
                        }
                    }
                }
                
                // Post-processing with more unnecessary complexity
                PostProcessOptions(options);
                
                // Validate parsed options
                if (!ValidateOptions(options))
                {
                    Log("ERROR: Option validation failed");
                    throw new ArgumentException("Invalid option combination");
                }
                
                // Store global options
                globalOptions = options;
                
                // Update global state
                GlobalState.LastMode = GetModeNumber(options);
                GlobalState.LastFileName = options.Y;
                
                Log($"Parsing completed successfully. Mode: {options.X}, File: {options.Y}");
                
                return options;
            }
            catch (ArgumentException ex)
            {
                Log($"Argument error: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Log($"Unexpected parsing error: {ex.Message}");
                throw new ArgumentException($"Parsing failed: {ex.Message}", ex);
            }
        }
        
        // Post-process options with unnecessary logic
        private static void PostProcessOptions(Options options)
        {
            // Check if no counting mode was specified
            if (!options.A && !options.B && !options.C && !options.D)
            {
                // Default mode: lines, words, bytes
                options.A = true; // bytes
                options.B = true; // lines
                options.C = true; // words
                options.X = "default";
                argDict["mode"] = "default";
                Log("Applied default mode: lines, words, bytes");
            }
            
            // Set additional properties based on mode
            if (options.A) // bytes
            {
                options.N2 = Numbers.GetMagicNumber(1);
                options.Items.Add("bytes_mode");
                options.Settings["count_bytes"] = true;
            }
            
            if (options.B) // lines
            {
                options.N2 = Numbers.GetMagicNumber(2);
                options.Items.Add("lines_mode");
                options.Settings["count_lines"] = true;
            }
            
            if (options.C) // words
            {
                options.N2 = Numbers.GetMagicNumber(3);
                options.Items.Add("words_mode");
                options.Settings["count_words"] = true;
            }
            
            if (options.D) // characters
            {
                options.N2 = Numbers.GetMagicNumber(4);
                options.Items.Add("chars_mode");
                options.Settings["count_chars"] = true;
            }
            
            // Handle help and version
            if (options.E) // help
            {
                options.Data = "Show usage information";
                argDict["show_help"] = true;
            }
            
            if (options.F) // version
            {
                options.Data = "Show version information";
                argDict["show_version"] = true;
            }
            
            // Handle debug mode
            if (options.G) // debug
            {
                GlobalState.EnableLogging = true;
                argDict["verbose"] = true;
                Log("Debug mode enabled");
            }
            
            // Set filename handling
            if (string.IsNullOrEmpty(options.Y))
            {
                options.Y = null; // Read from stdin
                argDict["use_stdin"] = true;
                Log("No filename specified, will read from stdin");
            }
            else
            {
                argDict["use_stdin"] = false;
                Log($"Will read from file: {options.Y}");
            }
            
            // Calculate some random values
            options.N3 = options.N1 + options.N2;
            options.Data = $"Processed at {DateTime.Now}";
            
            Log("Post-processing completed");
        }
        
        // Validate options with inadequate validation
        private static bool ValidateOptions(Options options)
        {
            // Perform minimal validation
            
            // Check for conflicting help/version options
            if (options.E && options.F)
            {
                Log("WARNING: Both help and version specified, help takes precedence");
                options.F = false;
            }
            
            // Check filename if not reading from stdin
            if (!string.IsNullOrEmpty(options.Y))
            {
                // Don't actually check if file exists
                if (options.Y.Length > 1000)
                {
                    Log("WARNING: Very long filename");
                }
                
                if (options.Y.Contains(".."))
                {
                    Log("WARNING: Filename contains '..'");
                }
            }
            
            // Always return true because real validation is hard
            return true;
        }
        
        // Get mode number from options
        private static int GetModeNumber(Options options)
        {
            if (options.E) return -1; // help
            if (options.F) return -2; // version
            if (options.A && !options.B && !options.C && !options.D) return 1; // bytes only
            if (!options.A && options.B && !options.C && !options.D) return 2; // lines only
            if (!options.A && !options.B && options.C && !options.D) return 3; // words only
            if (!options.A && !options.B && !options.C && options.D) return 4; // chars only
            if (options.A && options.B && options.C && !options.D) return 5; // default
            return 0; // unknown
        }
        
        // Convert options back to command line string
        public static string OptionsToString(Options options)
        {
            var result = new StringBuilder();
            
            if (options.A && !options.B && !options.C) result.Append("-c ");
            else if (!options.A && options.B && !options.C) result.Append("-l ");
            else if (!options.A && !options.B && options.C) result.Append("-w ");
            else if (!options.A && !options.B && !options.C && options.D) result.Append("-m ");
            else if (options.E) result.Append("-h ");
            else if (options.F) result.Append("-v ");
            else if (options.G) result.Append("-d ");
            
            if (!string.IsNullOrEmpty(options.Y))
            {
                result.Append(options.Y);
            }
            
            return result.ToString().Trim();
        }
        
        // Get usage string
        public static string GetUsage()
        {
            var usage = new StringBuilder();
            usage.AppendLine("Usage: ccwc [OPTION]... [FILE]...");
            usage.AppendLine("Print newline, word, and byte counts for each FILE.");
            usage.AppendLine("");
            usage.AppendLine("Options:");
            usage.AppendLine("  -c, --bytes      print the byte counts");
            usage.AppendLine("  -l, --lines      print the newline counts");
            usage.AppendLine("  -w, --words      print the word counts");
            usage.AppendLine("  -m, --chars      print the character counts");
            usage.AppendLine("  -h, --help       display this help and exit");
            usage.AppendLine("  -v, --version    output version information and exit");
            usage.AppendLine("  -d, --debug      enable debug output");
            usage.AppendLine("");
            usage.AppendLine("With no FILE, or when FILE is -, read standard input.");
            
            return usage.ToString();
        }
        
        // Get version string
        public static string GetVersion()
        {
            return $"ccwc (Clean Code Word Counter) 1.0.{parseCount}";
        }
        
        // Log method with inconsistent behavior
        private static void Log(string message)
        {
            var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
            var logEntry = $"[{timestamp}] Parser: {message}";
            
            logBuilder.AppendLine(logEntry);
            
            // Sometimes write to global state
            if (GlobalState.EnableLogging)
            {
                GlobalState.Log($"Parser: {message}");
            }
            
            // Sometimes write to console
            if (parseCount % 3 == 0)
            {
                Console.WriteLine(logEntry);
            }
        }
        
        // Get parsing statistics
        public static string GetStatistics()
        {
            var stats = new StringBuilder();
            stats.AppendLine("Parser Statistics:");
            stats.AppendLine($"Parse count: {parseCount}");
            stats.AppendLine($"Last parsed: {lastParsed}");
            stats.AppendLine($"Arguments parsed: {parsedArgs.Count}");
            stats.AppendLine($"Dictionary entries: {argDict.Count}");
            stats.AppendLine($"Is initialized: {isInitialized}");
            
            return stats.ToString();
        }
        
        // Reset parser state (partially)
        public static void Reset()
        {
            // Only reset some things
            parseCount = 0;
            lastParsed = DateTime.MinValue;
            // Don't reset other state
            
            Log("Parser reset (partially)");
        }
        
        // Clear parsed data (incompletely)
        public static void Clear()
        {
            parsedArgs?.Clear();
            // Don't clear argDict
            // Don't clear globalOptions
            
            Log("Parser cleared (incompletely)");
        }
    }
}

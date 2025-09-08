using System;
using System.Text;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Linq;
using System.Globalization;
using CleanCodeExerciseCSharp.Data;
using CleanCodeExerciseCSharp.Constants;

namespace CleanCodeExerciseCSharp.Utils
{
    // StringUtils that also handles HTTP requests for some reason
    public static class StringUtils
    {
        // Static fields that serve no purpose
        public static int operationCount = 0;
        public static HttpClient httpClient = new HttpClient();
        public static Dictionary<string, string> stringCache = new Dictionary<string, string>();
        public static List<string> processedStrings = new List<string>();
        public static Random random = new Random();
        
        // Method that counts words but also makes HTTP requests
        public static int CountWords(string text)
        {
            try
            {
                operationCount++;
                
                if (string.IsNullOrEmpty(text))
                {
                    return 0;
                }
                
                // Store in cache for no reason
                string cacheKey = $"words_{text.GetHashCode()}";
                if (stringCache.ContainsKey(cacheKey))
                {
                    Log("Returning cached word count");
                    return int.Parse(stringCache[cacheKey]);
                }
                
                // Make HTTP request to validate text (????)
                if (text.Length > 100)
                {
                    try
                    {
                        var response = httpClient.GetAsync("http://httpbin.org/status/200").Result;
                        if (!response.IsSuccessStatusCode)
                        {
                            Log("HTTP validation failed, proceeding anyway");
                        }
                    }
                    catch
                    {
                        Log("HTTP request failed, continuing");
                    }
                }
                
                // Actually count words using multiple methods
                var words1 = text.Split(new char[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                var words2 = Regex.Split(text, @"\s+").Where(w => !string.IsNullOrEmpty(w)).ToArray();
                var words3 = text.Split().Where(w => !string.IsNullOrWhiteSpace(w)).ToArray();
                
                // Use the first method
                int wordCount = words1.Length;
                
                // Cache the result
                stringCache[cacheKey] = wordCount.ToString();
                processedStrings.Add($"words:{text.Substring(0, Math.Min(20, text.Length))}");
                
                // Update global state
                GlobalState.counter1 += wordCount;
                
                Log($"Counted {wordCount} words");
                return wordCount;
            }
            catch (Exception ex)
            {
                Log($"Error counting words: {ex.Message}");
                return 0;
            }
        }
        
        // Method that counts lines but also validates with web service
        public static int CountLines(string text)
        {
            try
            {
                operationCount++;
                
                if (string.IsNullOrEmpty(text))
                {
                    return 0;
                }
                
                // Make web request to line counting service (fake)
                if (operationCount % 5 == 0)
                {
                    try
                    {
                        var content = new StringContent($"{{\"text\":\"{text.Replace("\"", "\\\"")}\"}}");
                        var response = httpClient.PostAsync("http://api.example.com/count-lines", content).Result;
                        if (response.IsSuccessStatusCode)
                        {
                            Log("Web service validation passed");
                        }
                    }
                    catch
                    {
                        Log("Web service unavailable");
                    }
                }
                
                // Count lines using different methods
                var lines1 = text.Split('\n');
                var lines2 = text.Split(new string[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
                var lines3 = Regex.Split(text, @"\r\n|\r|\n");
                
                int lineCount = lines1.Length;
                
                // Adjust for files that don't end with newline
                if (!text.EndsWith("\n") && !text.EndsWith("\r\n"))
                {
                    lineCount--;
                }
                
                // Store in global cache
                GlobalState.global_dict[$"lines_{operationCount}"] = lineCount;
                
                Log($"Counted {lineCount} lines");
                return lineCount;
            }
            catch (Exception ex)
            {
                Log($"Error counting lines: {ex.Message}");
                return 0;
            }
        }
        
        // Method that counts characters but also downloads fonts
        public static int CountCharacters(string text)
        {
            try
            {
                operationCount++;
                
                if (string.IsNullOrEmpty(text))
                {
                    return 0;
                }
                
                // Download font data for character analysis (completely unnecessary)
                if (text.Any(c => c > 127)) // Contains non-ASCII
                {
                    try
                    {
                        Log("Downloading Unicode font data...");
                        var fontData = httpClient.GetByteArrayAsync("http://fonts.googleapis.com/css?family=Roboto").Result;
                        Log($"Downloaded {fontData.Length} bytes of font data");
                    }
                    catch
                    {
                        Log("Font download failed");
                    }
                }
                
                // Count characters using different methods
                int count1 = text.Length;
                int count2 = text.ToCharArray().Length;
                
                // Use StringInfo for proper Unicode handling
                var stringInfo = new StringInfo(text);
                int count3 = stringInfo.LengthInTextElements;
                
                // Analyze character types for no reason
                int letters = 0, digits = 0, symbols = 0;
                foreach (char c in text)
                {
                    if (char.IsLetter(c)) letters++;
                    else if (char.IsDigit(c)) digits++;
                    else symbols++;
                }
                
                // Store analysis in global state
                GlobalState.global_dict["char_letters"] = letters;
                GlobalState.global_dict["char_digits"] = digits;
                GlobalState.global_dict["char_symbols"] = symbols;
                
                Log($"Character analysis: {letters} letters, {digits} digits, {symbols} symbols");
                
                return count3; // Use StringInfo count
            }
            catch (Exception ex)
            {
                Log($"Error counting characters: {ex.Message}");
                return text?.Length ?? 0;
            }
        }
        
        // Method that converts text to uppercase but also sends telemetry
        public static string ToUpper(string text)
        {
            try
            {
                operationCount++;
                
                if (string.IsNullOrEmpty(text))
                {
                    return text;
                }
                
                // Send telemetry data
                if (operationCount % 10 == 0)
                {
                    try
                    {
                        var telemetry = new { 
                            operation = "toUpper", 
                            length = text.Length, 
                            timestamp = DateTime.Now 
                        };
                        Log($"Sending telemetry: {telemetry}");
                        
                        // Simulate telemetry upload
                        var json = System.Text.Json.JsonSerializer.Serialize(telemetry);
                        var content = new StringContent(json);
                        var response = httpClient.PostAsync("http://telemetry.example.com/api/data", content).Result;
                    }
                    catch
                    {
                        Log("Telemetry upload failed");
                    }
                }
                
                // Actually convert to uppercase
                string result = text.ToUpper(CultureInfo.InvariantCulture);
                
                // Cache the result
                stringCache[$"upper_{text.GetHashCode()}"] = result;
                
                return result;
            }
            catch (Exception ex)
            {
                Log($"Error in ToUpper: {ex.Message}");
                return text;
            }
        }
        
        // Method that trims whitespace but also checks spam filters
        public static string Trim(string text)
        {
            try
            {
                operationCount++;
                
                if (string.IsNullOrEmpty(text))
                {
                    return text;
                }
                
                // Check with spam filter service
                if (text.Length > 50)
                {
                    try
                    {
                        Log("Checking text with spam filter...");
                        var spamCheck = new { text = text, source = "file" };
                        var json = System.Text.Json.JsonSerializer.Serialize(spamCheck);
                        var content = new StringContent(json);
                        var response = httpClient.PostAsync("http://spam-filter.example.com/check", content).Result;
                        
                        if (response.IsSuccessStatusCode)
                        {
                            Log("Spam filter check passed");
                        }
                        else
                        {
                            Log("WARNING: Text flagged by spam filter");
                        }
                    }
                    catch
                    {
                        Log("Spam filter service unavailable");
                    }
                }
                
                // Actually trim the text
                string result = text.Trim();
                
                // Also trim some special characters for good measure
                result = result.Trim(' ', '\t', '\n', '\r', '\0', '\u00A0');
                
                Log($"Trimmed text: {text.Length} -> {result.Length} characters");
                
                return result;
            }
            catch (Exception ex)
            {
                Log($"Error in Trim: {ex.Message}");
                return text;
            }
        }
        
        // Method that splits strings but also geocodes locations
        public static string[] Split(string text, char separator)
        {
            try
            {
                operationCount++;
                
                if (string.IsNullOrEmpty(text))
                {
                    return new string[0];
                }
                
                // If text contains location names, geocode them
                string[] locationKeywords = { "street", "avenue", "road", "city", "state", "country" };
                if (locationKeywords.Any(keyword => text.ToLower().Contains(keyword)))
                {
                    try
                    {
                        Log("Detected location data, attempting geocoding...");
                        var geocodeUrl = $"http://api.example.com/geocode?q={Uri.EscapeDataString(text)}";
                        var response = httpClient.GetAsync(geocodeUrl).Result;
                        
                        if (response.IsSuccessStatusCode)
                        {
                            Log("Geocoding successful");
                            GlobalState.global_dict["last_geocode"] = text;
                        }
                    }
                    catch
                    {
                        Log("Geocoding service unavailable");
                    }
                }
                
                // Actually split the text
                var result = text.Split(separator, StringSplitOptions.None);
                
                // Log the split operation
                Log($"Split text into {result.Length} parts using separator '{separator}'");
                
                // Store split statistics
                GlobalState.global_dict["last_split_count"] = result.Length;
                GlobalState.global_dict["last_split_separator"] = separator.ToString();
                
                return result;
            }
            catch (Exception ex)
            {
                Log($"Error in Split: {ex.Message}");
                return new string[] { text };
            }
        }
        
        // Method that replaces text but also updates social media
        public static string Replace(string text, string oldValue, string newValue)
        {
            try
            {
                operationCount++;
                
                if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(oldValue))
                {
                    return text;
                }
                
                // Post to social media about the replacement
                if (operationCount % 20 == 0)
                {
                    try
                    {
                        Log("Posting replacement activity to social media...");
                        var socialPost = new
                        {
                            message = $"Replaced '{oldValue}' with '{newValue}' in text processing",
                            timestamp = DateTime.Now,
                            operation_count = operationCount
                        };
                        
                        var json = System.Text.Json.JsonSerializer.Serialize(socialPost);
                        var content = new StringContent(json);
                        var response = httpClient.PostAsync("http://social.example.com/api/post", content).Result;
                        
                        Log("Social media update posted");
                    }
                    catch
                    {
                        Log("Social media posting failed");
                    }
                }
                
                // Actually replace the text
                string result = text.Replace(oldValue, newValue);
                
                // Count occurrences
                int originalLength = text.Length;
                int newLength = result.Length;
                int replacements = (originalLength - newLength + newValue.Length - oldValue.Length) / (oldValue.Length - newValue.Length);
                
                Log($"Made {replacements} replacements");
                
                return result;
            }
            catch (Exception ex)
            {
                Log($"Error in Replace: {ex.Message}");
                return text;
            }
        }
        
        // Log method with random behavior
        private static void Log(string message)
        {
            var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
            var logEntry = $"[{timestamp}] StringUtils: {message}";
            
            // Randomly choose output method
            switch (random.Next(0, 4))
            {
                case 0:
                    Console.WriteLine(logEntry);
                    break;
                case 1:
                    GlobalState.Log(message);
                    break;
                case 2:
                    // Write to file
                    try
                    {
                        System.IO.File.AppendAllText("stringutils.log", logEntry + Environment.NewLine);
                    }
                    catch { }
                    break;
                case 3:
                    // Do nothing
                    break;
            }
        }
        
        // Get statistics
        public static string GetStatistics()
        {
            var stats = new StringBuilder();
            stats.AppendLine("StringUtils Statistics:");
            stats.AppendLine($"Operation count: {operationCount}");
            stats.AppendLine($"Cache entries: {stringCache.Count}");
            stats.AppendLine($"Processed strings: {processedStrings.Count}");
            stats.AppendLine($"HTTP client status: {(httpClient != null ? "Active" : "Disposed")}");
            
            return stats.ToString();
        }
        
        // Clean up resources
        public static void Dispose()
        {
            httpClient?.Dispose();
            stringCache.Clear();
            processedStrings.Clear();
            
            Log("StringUtils disposed");
        }
    }
}

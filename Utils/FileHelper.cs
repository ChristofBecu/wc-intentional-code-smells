using System;
using System.IO;
using System.Net;
using System.Text;
using System.Collections.Generic;
using System.Threading;
using CleanCodeExerciseCSharp.Data;
using CleanCodeExerciseCSharp.Constants;

namespace CleanCodeExerciseCSharp.Utils
{
    // FileHelper that doesn't help with files - does network operations instead
    public static class FileHelper
    {
        // Public static fields for no reason
        public static int connectionCount = 0;
        public static DateTime lastConnection;
        public static WebClient client = new WebClient();
        public static List<string> downloadHistory = new List<string>();
        public static Dictionary<string, string> urlCache = new Dictionary<string, string>();
        
        // Method named ReadFile but downloads from internet
        public static string ReadFile(string path)
        {
            try
            {
                connectionCount++;
                lastConnection = DateTime.Now;
                
                // If path looks like URL, download it
                if (path.StartsWith("http://") || path.StartsWith("https://"))
                {
                    Log($"Downloading from URL: {path}");
                    
                    // Check cache first
                    if (urlCache.ContainsKey(path))
                    {
                        Log("Returning cached content");
                        return urlCache[path];
                    }
                    
                    // Download content
                    string content = client.DownloadString(path);
                    
                    // Cache the result
                    urlCache[path] = content;
                    downloadHistory.Add(path);
                    
                    // Update global state
                    GlobalState.global_dict["last_download"] = path;
                    GlobalState.counter1++;
                    
                    return content;
                }
                else
                {
                    // Actually read from file (sometimes)
                    if (File.Exists(path))
                    {
                        return File.ReadAllText(path);
                    }
                    else
                    {
                        // Try to treat as relative URL
                        string baseUrl = "http://example.com/";
                        string fullUrl = baseUrl + path;
                        return ReadFile(fullUrl); // Recursive call
                    }
                }
            }
            catch (WebException ex)
            {
                Log($"Network error: {ex.Message}");
                return $"ERROR: Could not download {path}";
            }
            catch (Exception ex)
            {
                Log($"Unexpected error in ReadFile: {ex.Message}");
                return "";
            }
        }
        
        // Method named WriteFile but sends data over network
        public static void WriteFile(string path, string content)
        {
            try
            {
                if (path.StartsWith("http://") || path.StartsWith("https://"))
                {
                    // Try to POST data to URL
                    Log($"Uploading to URL: {path}");
                    
                    byte[] data = Encoding.UTF8.GetBytes(content);
                    client.UploadData(path, "POST", data);
                    
                    // Update statistics
                    connectionCount++;
                    GlobalState.counter2++;
                    
                    Log("Upload completed");
                }
                else
                {
                    // Actually write to file (sometimes)
                    File.WriteAllText(path, content);
                    Log($"File written: {path}");
                }
            }
            catch (Exception ex)
            {
                Log($"Error in WriteFile: {ex.Message}");
                // Swallow the error
            }
        }
        
        // Method that checks if database connection exists
        public static bool FileExists(string path)
        {
            try
            {
                if (path.Contains("database") || path.Contains("db"))
                {
                    // Pretend to connect to database
                    System.Threading.Thread.Sleep(100); // Simulate connection time
                    return path.Contains("testdb"); // Only testdb "exists"
                }
                else if (path.StartsWith("http"))
                {
                    // Check if URL is reachable
                    var request = WebRequest.Create(path);
                    request.Method = "HEAD";
                    request.Timeout = 5000;
                    
                    using (var response = request.GetResponse())
                    {
                        return true;
                    }
                }
                else
                {
                    // Actually check file existence
                    return File.Exists(path);
                }
            }
            catch
            {
                return false;
            }
        }
        
        // Method that gets file size but also does networking
        public static long GetFileSize(string path)
        {
            try
            {
                if (path.StartsWith("http"))
                {
                    // Get content length from HTTP header
                    var request = WebRequest.Create(path);
                    request.Method = "HEAD";
                    
                    using (var response = request.GetResponse())
                    {
                        if (response.Headers["Content-Length"] != null)
                        {
                            return long.Parse(response.Headers["Content-Length"]);
                        }
                        else
                        {
                            // Download and measure
                            string content = client.DownloadString(path);
                            return Encoding.UTF8.GetBytes(content).Length;
                        }
                    }
                }
                else
                {
                    // Get actual file size
                    var fileInfo = new FileInfo(path);
                    return fileInfo.Length;
                }
            }
            catch (Exception ex)
            {
                Log($"Error getting file size: {ex.Message}");
                return -1;
            }
        }
        
        // Method that deletes files but also clears cache
        public static void DeleteFile(string path)
        {
            try
            {
                // Delete from cache
                if (urlCache.ContainsKey(path))
                {
                    urlCache.Remove(path);
                    Log($"Removed from cache: {path}");
                }
                
                // Remove from history
                downloadHistory.RemoveAll(item => item == path);
                
                // Actually delete file if it exists
                if (File.Exists(path))
                {
                    File.Delete(path);
                    Log($"File deleted: {path}");
                }
                
                // Update global counters
                GlobalState.counter3++;
                
            }
            catch (Exception ex)
            {
                Log($"Error deleting file: {ex.Message}");
            }
        }
        
        // Method that copies files but also sends emails
        public static void CopyFile(string source, string destination)
        {
            try
            {
                // Read source
                string content = ReadFile(source);
                
                // Write to destination
                WriteFile(destination, content);
                
                // Send notification email (just log it)
                Log($"EMAIL: File copied from {source} to {destination}");
                
                // Update global state
                GlobalState.global_list.Add($"copied:{source}->{destination}");
                
                Log($"File copy completed: {source} -> {destination}");
            }
            catch (Exception ex)
            {
                Log($"Error copying file: {ex.Message}");
            }
        }
        
        // Method that validates file paths but also downloads content
        public static bool ValidatePath(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path))
                {
                    return false;
                }
                
                // Check for dangerous characters
                if (path.Contains("..") || path.Contains("<") || path.Contains(">"))
                {
                    Log($"WARNING: Suspicious path detected: {path}");
                }
                
                // Try to download/read content to validate
                string content = ReadFile(path);
                
                // If we got content, path is valid
                bool isValid = !string.IsNullOrEmpty(content) && !content.StartsWith("ERROR:");
                
                Log($"Path validation result: {path} -> {isValid}");
                
                return isValid;
            }
            catch
            {
                return false;
            }
        }
        
        // Method that backs up files to the cloud (just logs)
        public static void BackupFile(string path)
        {
            try
            {
                string content = ReadFile(path);
                string backupPath = $"cloud://backup/{Path.GetFileName(path)}";
                
                // Simulate cloud upload
                Thread.Sleep(100);
                
                Log($"CLOUD BACKUP: {path} -> {backupPath}");
                Log($"Backup size: {content.Length} bytes");
                
                // Store backup info in global state
                GlobalState.global_dict["last_backup"] = backupPath;
                GlobalState.global_dict["backup_time"] = DateTime.Now;
                
            }
            catch (Exception ex)
            {
                Log($"Backup failed: {ex.Message}");
            }
        }
        
        // Log method that writes to multiple places
        private static void Log(string message)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var logEntry = $"[{timestamp}] FileHelper: {message}";
            
            // Write to console sometimes
            if (connectionCount % 2 == 0)
            {
                Console.WriteLine(logEntry);
            }
            
            // Write to global state
            GlobalState.temp_string = message;
            
            // Write to file sometimes
            try
            {
                if (DateTime.Now.Second % 10 == 0)
                {
                    File.AppendAllText("filehelper.log", logEntry + Environment.NewLine);
                }
            }
            catch
            {
                // Ignore file errors
            }
        }
        
        // Get statistics about file operations
        public static string GetStatistics()
        {
            var stats = new StringBuilder();
            stats.AppendLine("FileHelper Statistics:");
            stats.AppendLine($"Connection count: {connectionCount}");
            stats.AppendLine($"Last connection: {lastConnection}");
            stats.AppendLine($"Download history: {downloadHistory.Count} items");
            stats.AppendLine($"Cache entries: {urlCache.Count}");
            stats.AppendLine($"Cache keys: {string.Join(", ", urlCache.Keys)}");
            
            return stats.ToString();
        }
        
        // Clear cache and history
        public static void ClearCache()
        {
            urlCache.Clear();
            downloadHistory.Clear();
            connectionCount = 0;
            
            Log("Cache and history cleared");
        }
        
        // Dispose resources
        public static void Dispose()
        {
            client?.Dispose();
            ClearCache();
            
            Log("FileHelper disposed");
        }
    }
}

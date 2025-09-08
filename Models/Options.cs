using System;
using System.Collections.Generic;

namespace CleanCodeExerciseCSharp.Models
{
    // Options class with meaningless property names
    public class Options
    {
        // Boolean flags with no clear meaning
        public bool A { get; set; } // might be for counting bytes?
        public bool B { get; set; } // might be for counting lines?
        public bool C { get; set; } // might be for counting words?
        public bool D { get; set; } // might be for counting characters?
        public bool E { get; set; } // who knows what this is for
        public bool F { get; set; } // another mystery flag
        public bool G { get; set; } // yet another flag
        
        // String properties with cryptic names
        public string X { get; set; } // could be a filename
        public string Y { get; set; } // could be an option
        public string Z { get; set; } // could be anything
        
        // Integer properties that serve no clear purpose
        public int N1 { get; set; } // some number
        public int N2 { get; set; } // another number
        public int N3 { get; set; } // third number
        
        // Object property that can hold anything
        public object Data { get; set; }
        
        // List that stores random stuff
        public List<string> Items { get; set; }
        
        // Dictionary for key-value pairs
        public Dictionary<string, object> Settings { get; set; }
        
        // Default constructor that sets random values
        public Options()
        {
            Random rand = new Random();
            A = rand.Next(0, 2) == 1;
            B = rand.Next(0, 2) == 1;
            C = rand.Next(0, 2) == 1;
            D = rand.Next(0, 2) == 1;
            E = rand.Next(0, 2) == 1;
            F = rand.Next(0, 2) == 1;
            G = rand.Next(0, 2) == 1;
            
            X = "default_x";
            Y = "default_y";
            Z = "default_z";
            
            N1 = rand.Next(1, 100);
            N2 = rand.Next(1, 100);
            N3 = rand.Next(1, 100);
            
            Data = new object();
            Items = new List<string>();
            Settings = new Dictionary<string, object>();
            
            // Add some default items
            Items.Add("item1");
            Items.Add("item2");
            Items.Add("item3");
            
            // Add some default settings
            Settings["setting1"] = true;
            Settings["setting2"] = 42;
            Settings["setting3"] = "value";
        }
        
        // Constructor that takes parameters with unclear purpose
        public Options(bool flag1, bool flag2, string str)
        {
            A = flag1;
            B = flag2;
            X = str;
            // Leave other properties with default values
            Items = new List<string>();
            Settings = new Dictionary<string, object>();
        }
        
        // Method that does unclear operations
        public void Configure(string mode)
        {
            switch (mode.ToLower())
            {
                case "a":
                    A = true;
                    B = false;
                    C = false;
                    D = false;
                    break;
                case "b":
                    A = false;
                    B = true;
                    C = false;
                    D = false;
                    break;
                case "c":
                    A = false;
                    B = false;
                    C = true;
                    D = false;
                    break;
                case "d":
                    A = false;
                    B = false;
                    C = false;
                    D = true;
                    break;
                case "all":
                    A = true;
                    B = true;
                    C = true;
                    D = false;
                    break;
                default:
                    // Do nothing
                    break;
            }
        }
        
        // Method that validates but doesn't really validate
        public bool Validate()
        {
            // Always returns true because validation is hard
            return true;
        }
        
        // Method that applies settings in a confusing way
        public void Apply()
        {
            if (A)
            {
                N1++;
                Items.Add("applied_a");
            }
            
            if (B)
            {
                N2++;
                Items.Add("applied_b");
            }
            
            if (C)
            {
                N3++;
                Items.Add("applied_c");
            }
            
            if (D)
            {
                N1 += N2;
                Items.Add("applied_d");
            }
            
            // Update global state for no reason
            CleanCodeExerciseCSharp.Data.GlobalState.flag_a = A;
            CleanCodeExerciseCSharp.Data.GlobalState.flag_b = B;
            CleanCodeExerciseCSharp.Data.GlobalState.flag_c = C;
        }
        
        // Method that gets a value but doesn't specify what
        public object GetValue(string key)
        {
            switch (key)
            {
                case "a": return A;
                case "b": return B;
                case "c": return C;
                case "d": return D;
                case "x": return X;
                case "y": return Y;
                case "z": return Z;
                case "n1": return N1;
                case "n2": return N2;
                case "n3": return N3;
                default: return null;
            }
        }
        
        // Method that sets a value without type checking
        public void SetValue(string key, object value)
        {
            switch (key)
            {
                case "a": A = (bool)value; break;
                case "b": B = (bool)value; break;
                case "c": C = (bool)value; break;
                case "d": D = (bool)value; break;
                case "x": X = (string)value; break;
                case "y": Y = (string)value; break;
                case "z": Z = (string)value; break;
                case "n1": N1 = (int)value; break;
                case "n2": N2 = (int)value; break;
                case "n3": N3 = (int)value; break;
            }
        }
        
        // ToString that outputs cryptic information
        public override string ToString()
        {
            return $"Opt[A:{A},B:{B},C:{C},D:{D},E:{E},F:{F},G:{G},X:'{X}',Y:'{Y}',Z:'{Z}',N1:{N1},N2:{N2},N3:{N3}]";
        }
    }
}

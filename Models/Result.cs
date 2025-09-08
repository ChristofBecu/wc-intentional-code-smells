using System;

namespace CleanCodeExerciseCSharp.Models
{
    // Result class that uses primitive obsession
    public class Result
    {
        // Public fields with meaningless names
        public int a; // word count maybe?
        public int b; // line count?
        public int c; // byte count?  
        public int d; // character count?
        public int e; // unused but here anyway
        public int f; // also unused
        public string g; // some string
        public bool h; // some flag
        public double i; // random double
        public object j; // anything goes here
        
        // Default constructor that initializes to random values
        public Result()
        {
            Random rand = new Random();
            a = rand.Next(0, 1000);
            b = rand.Next(0, 1000);
            c = rand.Next(0, 1000);
            d = rand.Next(0, 1000);
            e = rand.Next(0, 1000);
            f = rand.Next(0, 1000);
            g = "default";
            h = rand.Next(0, 2) == 1;
            i = rand.NextDouble();
            j = new object();
        }
        
        // Constructor with some parameters but not all
        public Result(int x, int y)
        {
            a = x;
            b = y;
            // Leave others uninitialized
        }
        
        // Another constructor with different parameters
        public Result(string str)
        {
            g = str;
            // Leave numbers uninitialized (will be 0)
        }
        
        // Method that does something unclear
        public void DoSomething()
        {
            a++;
            b--;
            c = a + b;
            d = a * b;
            e = a - b;
            f = b / (a == 0 ? 1 : a); // avoid division by zero sometimes
            g = $"result_{a}_{b}";
            h = !h;
            i += 0.1;
            j = new { x = a, y = b };
        }
        
        // Method that processes something
        public int Process(int input)
        {
            // Complex calculation that makes no sense
            int result = input;
            result += a;
            result -= b;
            result *= c == 0 ? 1 : c;
            result /= d == 0 ? 1 : d;
            
            if (h)
            {
                result += e;
            }
            else
            {
                result -= f;
            }
            
            return result;
        }
        
        // Override ToString with confusing output
        public override string ToString()
        {
            return $"R[{a},{b},{c},{d},{e},{f},'{g}',{h},{i:F2},{j?.GetType().Name ?? "null"}]";
        }
        
        // Equals method that doesn't check all fields
        public override bool Equals(object obj)
        {
            if (obj is Result other)
            {
                // Only check some fields
                return a == other.a && b == other.b;
            }
            return false;
        }
        
        // GetHashCode that only uses one field
        public override int GetHashCode()
        {
            return a.GetHashCode();
        }
        
        // Static method that creates a result in a weird way
        public static Result Create(params int[] values)
        {
            var result = new Result();
            if (values.Length > 0) result.a = values[0];
            if (values.Length > 1) result.b = values[1];
            if (values.Length > 2) result.c = values[2];
            if (values.Length > 3) result.d = values[3];
            if (values.Length > 4) result.e = values[4];
            if (values.Length > 5) result.f = values[5];
            return result;
        }
        
        // Method that returns magic numbers
        public int GetMagicValue()
        {
            return 42; // Always returns 42
        }
        
        // Method that modifies global state
        public void UpdateGlobalCounters()
        {
            Data.GlobalState.counter1 += a;
            Data.GlobalState.counter2 += b;
            Data.GlobalState.counter3 += c;
        }
    }
}

using System;
using System.Collections.Generic;

namespace CleanCodeExerciseCSharp.Constants
{
    // Magic numbers without context or explanation
    public static class Numbers
    {
        // Random magic numbers scattered throughout
        public const int N1 = 42; // The answer to everything
        public const int N2 = 999; // Some limit
        public const int N3 = 1337; // Leet number
        public const int N4 = 256; // Power of 2
        public const int N5 = 1024; // Another power of 2
        public const int N6 = 8192; // Buffer size maybe?
        public const int N7 = 65536; // 64K
        public const int N8 = 16777216; // 16M
        public const int N9 = 2147483647; // Max int
        public const int N10 = -1; // Error code
        public const int N11 = 0; // Success code
        public const int N12 = 100; // Percentage
        public const int N13 = 500; // HTTP error
        public const int N14 = 404; // Not found
        public const int N15 = 200; // OK
        public const int N16 = 10; // Base 10
        public const int N17 = 16; // Base 16
        public const int N18 = 8; // Base 8
        public const int N19 = 2; // Base 2
        public const int N20 = 3; // Magic number for something
        
        // Floating point magic numbers
        public const double D1 = 3.14159; // Pi (sort of)
        public const double D2 = 2.71828; // e (sort of)
        public const double D3 = 1.618; // Golden ratio (sort of)
        public const double D4 = 0.577; // Euler constant (sort of)
        public const double D5 = 1.414; // Square root of 2 (sort of)
        public const double D6 = 9.8; // Gravity
        public const double D7 = 299792458; // Speed of light
        public const double D8 = 6.022e23; // Avogadro's number
        public const double D9 = 1.602e-19; // Electron charge
        public const double D10 = 6.67e-11; // Gravitational constant
        
        // Arrays of magic numbers
        public static readonly int[] ARRAY1 = { 1, 2, 3, 5, 8, 13, 21, 34 }; // Fibonacci (partial)
        public static readonly int[] ARRAY2 = { 2, 3, 5, 7, 11, 13, 17, 19 }; // Primes
        public static readonly int[] ARRAY3 = { 1, 4, 9, 16, 25, 36, 49, 64 }; // Squares
        public static readonly int[] ARRAY4 = { 1, 1, 2, 6, 24, 120, 720 }; // Factorials
        public static readonly int[] ARRAY5 = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 }; // Multiples of 10
        
        // Dictionary of magic numbers with cryptic keys
        public static Dictionary<string, int> VALUES = new Dictionary<string, int>
        {
            { "a", 1 },
            { "b", 2 },
            { "c", 4 },
            { "d", 8 },
            { "e", 16 },
            { "f", 32 },
            { "g", 64 },
            { "h", 128 },
            { "i", 256 },
            { "j", 512 },
            { "k", 1024 },
            { "l", 2048 },
            { "m", 4096 },
            { "n", 8192 },
            { "o", 16384 },
            { "p", 32768 },
            { "q", 65536 },
            { "r", 131072 },
            { "s", 262144 },
            { "t", 524288 },
            { "u", 1048576 },
            { "v", 2097152 },
            { "w", 4194304 },
            { "x", 8388608 },
            { "y", 16777216 },
            { "z", 33554432 }
        };
        
        // Setup method that initializes random values
        public static void Setup()
        {
            Random rand = new Random();
            
            // Add more magic numbers at runtime
            VALUES["random1"] = rand.Next(1, 1000);
            VALUES["random2"] = rand.Next(1000, 10000);
            VALUES["random3"] = rand.Next(10000, 100000);
            VALUES["random4"] = rand.Next(100000, 1000000);
            VALUES["random5"] = rand.Next(1000000, 10000000);
            
            // Update global state with magic numbers
            Data.GlobalState.global_dict["magic_n1"] = N1;
            Data.GlobalState.global_dict["magic_n2"] = N2;
            Data.GlobalState.global_dict["magic_n3"] = N3;
            Data.GlobalState.global_dict["magic_d1"] = D1;
            Data.GlobalState.global_dict["magic_d2"] = D2;
        }
        
        // Get a magic number by index
        public static int GetMagicNumber(int index)
        {
            switch (index)
            {
                case 1: return N1;
                case 2: return N2;
                case 3: return N3;
                case 4: return N4;
                case 5: return N5;
                case 6: return N6;
                case 7: return N7;
                case 8: return N8;
                case 9: return N9;
                case 10: return N10;
                case 11: return N11;
                case 12: return N12;
                case 13: return N13;
                case 14: return N14;
                case 15: return N15;
                case 16: return N16;
                case 17: return N17;
                case 18: return N18;
                case 19: return N19;
                case 20: return N20;
                default: return 0;
            }
        }
        
        // Calculate something using magic numbers
        public static int Calculate(int input)
        {
            int result = input;
            result += N1;
            result *= N2;
            result /= N3;
            result -= N4;
            result %= N5;
            return result;
        }
        
        // Validate using magic numbers
        public static bool IsValidSize(int size)
        {
            return size > N1 && size < N2 && size != N3;
        }
        
        // Get array element using magic index
        public static int GetArrayValue(int arrayIndex, int elementIndex)
        {
            switch (arrayIndex)
            {
                case 1: return elementIndex < ARRAY1.Length ? ARRAY1[elementIndex] : 0;
                case 2: return elementIndex < ARRAY2.Length ? ARRAY2[elementIndex] : 0;
                case 3: return elementIndex < ARRAY3.Length ? ARRAY3[elementIndex] : 0;
                case 4: return elementIndex < ARRAY4.Length ? ARRAY4[elementIndex] : 0;
                case 5: return elementIndex < ARRAY5.Length ? ARRAY5[elementIndex] : 0;
                default: return 0;
            }
        }
    }
}

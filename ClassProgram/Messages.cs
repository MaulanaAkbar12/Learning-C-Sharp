// jangan lupa menggnuakan static agar bisa diakses tanpa membuat objek dari class tersebut
// dan juga gunakna public agar bisa diakses dari luar class tersebut

using System;
using System.Collections.Generic;
using System.Text;

namespace ClassProgram
{
    public static class Messages
    {
        public static void Hello()
        {
            Console.WriteLine("Hello, World!");
        }
        public static void Goodbye()
        {
            Console.WriteLine("Goodbye, World!");
        }   
    }
}

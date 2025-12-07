using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    [Flags]
    public enum FileAccess
    {
        None = 0,
        Read = 1,
        Write = 2,
        Execute = 4
    }

    public struct File
    {
        public FileAccess Permissions;

        public bool CanRead()
        {
            return Permissions.HasFlag(FileAccess.Read);
        }

        public bool CanWrite()
        {
            return Permissions.HasFlag(FileAccess.Write);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var f = new File { Permissions = FileAccess.Read | FileAccess.Write };
            Console.WriteLine(f.CanRead());
            Console.WriteLine(f.CanWrite());
        }
    }
}


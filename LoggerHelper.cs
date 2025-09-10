using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeriLogDemo
{
    public static class LoggerHelper
    {
        public static void Flush()
        {
            Serilog.Log.CloseAndFlush();
        }
    }
}
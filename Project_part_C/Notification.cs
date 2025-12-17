using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_part_C
{
    public static class Notification
    {        
        public static Action<string, bool>? Handler;
        public static void Push(string message, bool isSuccess)
        {
            Handler?.Invoke(message, isSuccess);
        }
    }
}

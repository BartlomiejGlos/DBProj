using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace stDbSetup
{
    internal static class Config
    {
        public static int RowAmount { get; set; } = 7;
        public static int ParkPerRow { get; set; } = 11;
        public static int YOffSet => Config.ParkPerRow * 3;
        public static int XOutOffset => Config.RowAmount / 2 * 17 + Config.RowAmount / 2 +5;
    }

    internal static class Helpers
    {
        private static Queue<(int, int, int)> _clearQue = new Queue<(int, int, int)>();
        private static Queue<(int, int, int)>ClearQue { 
            get
            {
                if(_clearQue.Count > 5 )
                {
                   foreach(var i in _clearQue.Reverse())
                   {
                       ClearQueMess(i);
                   }
                    _clearQue.Clear();
                }
                return _clearQue;
            } 
            set 
            { 
                _clearQue = value;
            }
        }
        private static bool _clearShowList = false;
        private static Queue<(int, int, int)> _showList = new();
        private static Queue<(int, int, int)> ShowList { 
            get {
                if (_clearShowList)
                {
                    foreach(var i in _showList)
                    {
                        ClearQueMess(i);
                    }
                    _showList.Clear();
                    return _showList;
                }
                return _showList;
            } 
            set {
                _showList = value;
            }
        }
        public static void DisplayList(string message, ConsoleColor color)
        {
            if(!(ShowList.Count == 0))
            {
                Helpers.SetOut(message, ShowList.Last().Item1, ShowList.Last().Item2+1, color);
                ShowList.Enqueue((ShowList.Last().Item1, ShowList.Last().Item2+1, message.Length));
                return;
            }
            Helpers.SetOut(message, Config.XOutOffset +5, Config.YOffSet +6, color);
            ShowList.Enqueue((Config.XOutOffset + 5, Config.YOffSet + 6, message.Length));
        }
        public static void ClearQueMess((int, int, int) tups)
        {
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.Black;
            string a = "";
            for(int i = tups.Item3; i > 0; i--)
            {
                 a += " ";
            }
            Console.SetCursorPosition(tups.Item1, tups.Item2);
            Console.Write(a);
        }
        public static void ExceptionMessage(string message)
        {
            int y = Config.YOffSet-20;
            y += ClearQue.Count;
            ClearQue.Enqueue((Config.XOutOffset+8, y, message.Length));
            Console.SetCursorPosition(Config.XOutOffset+8, y);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ForegroundColor = ConsoleColor.White;
            Console.ReadKey(true);
        }
        public static void StandardWrite(string message, ConsoleColor color)
        {
            Console.SetCursorPosition(Config.XOutOffset+5, Config.YOffSet+5);
            Console.Write("                                                               ");
            Console.SetCursorPosition(Config.XOutOffset+5, Config.YOffSet+5);
            Console.Write(message);
        }
        public static string StandardIn(ConsoleColor color)
        {
            WrapInputBox();
            Console.SetCursorPosition(Config.XOutOffset+5, ShowList.Last().Item2+3);
            Console.ForegroundColor = color;
            string message = Console.ReadLine();
            Helpers.ClearLastOutPut(Config.XOutOffset+5, ShowList.Last().Item2+3, message);
            _clearShowList = true;
            return message.ToUpper();
        }
       public static SecureString PassWord()
        {
            int i = 0;
            SecureString hidden = new();
            var res = Console.ReadKey(true);
            Helpers.WrapInputBox();
            while(res.Key != ConsoleKey.Enter)
            {
                if(res.Key != ConsoleKey.Delete)
                {
                    Helpers.SetOut("*", Config.XOutOffset + 5 + i, ShowList.Last().Item2+3, ConsoleColor.Green);
                    char parsed;
                    if (char.TryParse(res.KeyChar.ToString(), out parsed));
                    {
                        hidden.AppendChar(parsed);
                        i++;
                    }
                }
                else
                {
                    hidden.RemoveAt(hidden.Length - 1);
                }
                res = Console.ReadKey(true);
            }
            ShowList.Enqueue((Config.XOutOffset + 5, ShowList.Last().Item2 + 3, hidden.Length));
            return hidden;
        }
        public static string StandardIn(ConsoleColor color, bool clear)
        {
           if (clear)
            {
                return Helpers.StandardIn(color);
            }
            while (true)
            {
                WrapInputBox();
                Console.SetCursorPosition(Config.XOutOffset+5, ShowList.Last().Item2+3);
                Console.ForegroundColor = color;
                string? message = Console.ReadLine();
                ShowList.Enqueue((Config.XOutOffset + 5, ShowList.Last().Item2 + 3, (message?? "").Length));
                _clearShowList = true;
                return (message ?? "");
            }
        }
        private static void WrapInputBox()
        {
            var Y = ShowList.Last().Item2;
            var X = Config.XOutOffset + 4;
            const string border = "*****************";
            const string side = "*";
            Helpers.SetOut(border, X-1, Y+2, ConsoleColor.Green);
            Helpers.SetOut(side, X - 1, Y+3, ConsoleColor.Green);
            Helpers.SetOut(side, X + border.Length - 2, Y+3, ConsoleColor.Green);
            Helpers.SetOut(border, X - 1, Y+4, ConsoleColor.Green);
        }
        public static void ClearLastOutPut(int x, int y, string output)
        {
            string clearLen = string.Empty;
            for (int i = output.Length; i > 0; i--) 
                clearLen += " ";
            Helpers.SetOut(clearLen, x, y, ConsoleColor.Black);
        }
        public static void PrintRows(int len, int h)
        {
            int revMod = (Config.RowAmount % 2 == 1) ? 0 : 1;
            Console.CursorTop = 5;
            Console.CursorLeft = 5;
            for(int i =h; i > 0; i--)
            {
                for(int k = len; k> 0; k--)
                {
                    WriteoutSpace();
                    WriteoutSpace();
                    Console.CursorTop++;
                }
                if(i % 2 == revMod)
                {
                    Console.CursorLeft += 3;
                }
                Console.CursorLeft += 7;
                Console.CursorTop = 5;
            }
        }
        private static void WriteoutSpace()
        {
                Console.Write("****** ");
                Console.CursorTop++;
                Console.CursorLeft -= 7;
        }
        private static string FormatSpan(TimeSpan span)
        {
            return span.TotalSeconds.ToString("N");
        }
        public static void SetOut(string message, int x, int y, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            
            Console.SetCursorPosition(x, y);
            Console.Write(message);
            Console.ForegroundColor = ConsoleColor.Gray;
        }
    }
}

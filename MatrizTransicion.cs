using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompiladorGUI
{
    internal class MatrizTransicion
    {
        private readonly int[,] _matriz =
        {
            /*0 INICIO*/
            { 1, 2, 0, 501, 4, 5, 6, 7, 300, 300, 300, 300, 300, 300, 300, 300, 300, 300, 300, 501 },

            /*1 ID*/
            { 1, 1, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100 },

            /*2 NUMERO*/
            { 200, 2, 200, 8, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200 },

            /*3 (NO USADO)*/
            { 501, 501, 501, 501, 501, 501, 501, 501, 501, 501, 501, 501, 501, 501, 501, 501, 501, 501, 501, 501 },

            /*4 = */
            { 304, 304, 304, 304, 305, 304, 304, 304, 304, 304, 304, 304, 304, 304, 304, 304, 304, 304, 304, 304 },

            /*5 > */
            { 306, 306, 306, 306, 307, 306, 306, 306, 306, 306, 306, 306, 306, 306, 306, 306, 306, 306, 306, 306 },

            /*6 < */
            { 308, 308, 308, 308, 309, 308, 308, 308, 308, 308, 308, 308, 308, 308, 308, 308, 308, 308, 308, 308 },

            /*7 / */
            { 310, 310, 310, 310, 310, 310, 310, 400, 310, 310, 310, 310, 310, 310, 310, 310, 310, 310, 310, 310 },

            /*8 FLOTANTE*/
            { 201, 8, 201, 201, 201, 201, 201, 201, 201, 201, 201, 201, 201, 201, 201, 201, 201, 201, 201, 201 }
        };

        public int ObtenerColumna(char c)
        {
            if (char.IsLetter(c) || c == '_') return 0;  
            if (char.IsDigit(c)) return 1;               
            if (char.IsWhiteSpace(c)) return 2;          
            if (c == '.') return 3;                      
            if (c == '=') return 4;
            if (c == '>') return 5;
            if (c == '<') return 6;
            if (c == '/') return 7;

            if (c == '+') return 8;
            if (c == '-') return 9;
            if (c == '*') return 10;
            if (c == ';') return 11;
            if (c == ':') return 12;
            if (c == '(') return 13;
            if (c == ')') return 14;
            if (c == '{') return 15;
            if (c == '}') return 16;
            if (c == ',') return 17;
            if (c == '\'') return 18;

            return 19; //error
        }

        public int SiguienteEstado(int estado, int columna)
        {
            if (estado < 0 || estado >= _matriz.GetLength(0)) return 501;
            return _matriz[estado, columna];
        }
    }
}

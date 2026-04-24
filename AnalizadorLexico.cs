using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompiladorGUI
{
    internal class AnalizadorLexico
    {
        private readonly MatrizTransicion _matriz;
        private readonly PalabrasReservadas _palabrasReservadas;

        public AnalizadorLexico()
        {
            _matriz = new MatrizTransicion();
            _palabrasReservadas = new PalabrasReservadas();
        }

        public ResultadoLexico Analizar(CodigoFuente fuente)
        {
            var resultado = new ResultadoLexico();
            resultado.AgregarAviso("LEXICO INICIADO");

            try
            {
                for (int numLinea = 1; numLinea <= fuente.NumeroLineas; numLinea++)
                {
                    ProcesarLinea(fuente.ObtenerLinea(numLinea), numLinea, resultado);
                }
                resultado.AgregarAviso("LEXICO FINALIZADO EXITOSAMENTE");
            }
            catch (Exception ex)
            {
                resultado.AgregarAviso("ERROR GRAVE EN LEXICO: " + ex.Message);
            }

            return resultado;
        }

        private void ProcesarLinea(string lineaOriginal, int numLinea, ResultadoLexico resultado)
        {
            int estado = 0;
            var lexema = new StringBuilder();
            int token = 0;

            string linea = (lineaOriginal ?? string.Empty) + " ";

            for (int i = 0; i < linea.Length; i++)
            {
                char c = linea[i];
                int columna = _matriz.ObtenerColumna(c);
                int valorMatriz = _matriz.SiguienteEstado(estado, columna);

                if (valorMatriz == 0)
                {
                    estado = 0;
                    lexema.Clear();
                }
                else if (valorMatriz < 100)
                {
                    estado = valorMatriz;
                    lexema.Append(c);
                }
                else if (valorMatriz == 400)
                {
                    break; 
                }
                else if (valorMatriz >= 100 && valorMatriz < 400)
                {
                    string lex = lexema.ToString();

                    if (valorMatriz == 100) token = _palabrasReservadas.ObtenerToken(lex);
                    else if (valorMatriz == 200) token = 200;
                    else if (valorMatriz == 201) token = 201;
                    else if (valorMatriz == 300) { token = 300; lex = c.ToString(); }
                    else token = valorMatriz; // Operadores compuestos

                    if (valorMatriz == 300)
                    {
                        token = ObtenerTokenSimbolo(c);
                        lex = c.ToString();

                        resultado.Tokens.Add(new Token(token, lex, numLinea));
                        estado = 0;
                        lexema.Clear();
                    }
                    else
                    {
                        resultado.Tokens.Add(new Token(token, lex, numLinea));
                        lexema.Clear();
                        estado = 0;
                        i--;
                    }
                }
                else if (valorMatriz > 500)
                {
                    resultado.AgregarAviso($"ERROR: En linea [{numLinea}] simbolo no reconocido: '{c}'");
                    estado = 0;
                    lexema.Clear();
                }
            }
        }

        private int ObtenerTokenSimbolo(char c)
        {
            switch (c)
            {
                case '(': return 310;
                case ')': return 311;
                case '{': return 312;
                case '}': return 313;
                case '+': return 314;
                case '-': return 315;
                case '*': return 316;
                case ';': return 317;
                case ':': return 318;
                case ',': return 319;
                case '\'': return 320;
                default: return 399;
            }
        }

    }
}

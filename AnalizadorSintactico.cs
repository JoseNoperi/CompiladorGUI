using System;
using System.Collections.Generic;
using System.Linq;
using CompiladorGUI;

namespace Compilador
{
    public class AnalizadorSintactico
    {
        private List<Token> _tokens = new List<Token>();
        private int _posicionActual;
        private Token _tokenActual = null;
        public List<string> Errores = new List<string>();

        private const int TKN_ID = 101;
        private const int TKN_PROGRAM = 102;
        private const int TKN_VAR = 103;
        private const int TKN_PROCEDURE = 104;
        private const int TKN_BEGIN = 105;
        private const int TKN_END = 106;
        private const int TKN_INT = 107;
        private const int TKN_FLOAT = 108;
        private const int TKN_IF = 109;
        private const int TKN_THEN = 110;
        private const int TKN_ELSE = 111;
        private const int TKN_WHILE = 112;
        private const int TKN_DO = 113;
        private const int TKN_PRINT = 114;
        private const int TKN_WRITELN = 115;
        private const int TKN_WRITE = 116;
        private const int TKN_ENTERO = 201;
        private const int TKN_REAL = 202;
        private const int TKN_COMENTARIO = 400;

        public void Parse(List<Token> tokensTotales)
        {
            _tokens = tokensTotales.Where(t => t.Tipo != TKN_COMENTARIO).ToList();
            Errores.Clear();
            _posicionActual = 0;

            if (_tokens.Count == 0)
            {
                Errores.Add("El código fuente está vacio o no generó tokens válidos.");
                return;
            }

            _tokenActual = _tokens[_posicionActual];

            try
            {
                ParserPrograma();

                if (_posicionActual < _tokens.Count && _tokenActual.Tipo != -1)
                {
                    Errores.Add($"Error en Linea {_tokenActual.Linea}: Tokens inesperados después del fin del programa '{_tokenActual.Lexema}'.");
                }
            }
            catch (Exception ex)
            {
                Errores.Add(ex.Message);
            }
        }

        private void ParserPrograma()
        {
            MatchTipo(TKN_PROGRAM, "Se esperaba 'PROGRAM'");
            MatchTipo(TKN_ID, "Se esperaba identificador del programa");
            MatchLexema(";", "Falta ';' después del identificador del programa");
            ParserBloque();
            MatchLexema(".", "Falta '.' al finalizar el programa");
        }

        private void MatchTipo(int tipoEsperado, string mensajeError)
        {
            if (_tokenActual.Tipo == tipoEsperado)
            {
                Avanzar();
            }
            else
            {
                throw new Exception($"Error sintáctico en Linea {_tokenActual.Linea}: {mensajeError}. Encontrado '{_tokenActual.Lexema}'.");
            }
        }

        private void Avanzar()
        {
            _posicionActual++;
            if (_posicionActual < _tokens.Count)
            {
                _tokenActual = _tokens[_posicionActual];
            }
            else
            {
                _tokenActual = new Token(-1, "EOF", _tokenActual?.Linea ?? 0);
            }
        }

        private void MatchLexema(string lexemaEsperado, string mensajeError)
        {
            if (_tokenActual.Lexema == lexemaEsperado)
            {
                Avanzar();
            }
            else
            {
                throw new Exception($"Error sintáctico en linea {_tokenActual.Linea}: {mensajeError}. Encontrado '{_tokenActual.Lexema}'.");
            }
        }

        private bool CheckLexema(string lexemaEsperado)
        {
            return _tokenActual != null && _tokenActual.Lexema == lexemaEsperado;
        }

        private void ParserBloque()
        {
            if (_tokenActual != null && _tokenActual.Tipo == TKN_VAR)
            {
                ParserDeclaracionesVariables();
            }

            while (_tokenActual != null && _tokenActual.Tipo == TKN_PROCEDURE)
            {
                ParserDeclaracionProcedimiento();
            }

            MatchTipo(TKN_BEGIN, "Se esperaba 'BEGIN'");
            ParserInstrucciones();
            MatchTipo(TKN_END, "Se esperaba 'END'");
        }

        private void ParserDeclaracionesVariables()
        {
            MatchTipo(TKN_VAR, "Se esperaba 'VAR'");

            while (_tokenActual != null && _tokenActual.Tipo == TKN_ID)
            {
                MatchTipo(TKN_ID, "Se esperaba identificador de variable");

                while (CheckLexema(","))
                {
                    Avanzar();
                    MatchTipo(TKN_ID, "Se esperaba identificador después de la ','");
                }

                MatchLexema(":", "Falta ':' en la declaración de variable");
                ParserTipo();
                MatchLexema(";", "Falta ';' al final de la declaración de variable");
            }
        }

        private void ParserTipo()
        {
            if (_tokenActual.Tipo == TKN_INT || _tokenActual.Tipo == TKN_FLOAT)
            {
                Avanzar();
            }
            else
            {
                throw new Exception($"Error sintáctico en linea {_tokenActual.Linea}: Se esperaba un tipo válido. Encontrado '{_tokenActual.Lexema}'.");
            }
        }

        private void ParserDeclaracionProcedimiento()
        {
            MatchTipo(TKN_PROCEDURE, "Se esperaba 'PROCEDURE'");
            MatchTipo(TKN_ID, "Se esperaba identificador del procedimiento");

            if (CheckLexema("("))
            {
                Avanzar();
                MatchTipo(TKN_ID, "Se esperaba identificador de parámetro");
                MatchLexema(":", "Falta ':' en parámetro");
                ParserTipo();
                MatchLexema(")", "Falta ')' en la lista de parámetros");
            }

            MatchLexema(";", "Falta ';' después de los parámetros");
            ParserBloque();
            MatchLexema(";", "Falta ';' al finalizar el procedimiento");
        }

        private void ParserInstrucciones()
        {
            ParserInstruccion();

            while (CheckLexema(";"))
            {
                Avanzar();
                ParserInstruccion();
            }
        }

        private void ParserInstruccion()
        {
            if (_tokenActual == null) return;

            if (_tokenActual.Tipo == TKN_ID)
            {
                Avanzar();
                MatchLexema("=", "Se esperaba '=' para la asignación");
                ParserExpresion();
            }
            else if (_tokenActual.Tipo == TKN_BEGIN)
            {
                Avanzar();
                ParserInstrucciones();
                MatchTipo(TKN_END, "Se esperaba 'END'");
            }
            else if (_tokenActual.Tipo == TKN_IF)
            {
                Avanzar();
                ParserExpresion();
                MatchTipo(TKN_THEN, "Se esperaba 'THEN'");
                ParserInstruccion();

                if (_tokenActual != null && _tokenActual.Tipo == TKN_ELSE)
                {
                    Avanzar();
                    ParserInstruccion();
                }
            }
            else if (_tokenActual.Tipo == TKN_WHILE)
            {
                Avanzar();
                ParserExpresion();
                MatchTipo(TKN_DO, "Se esperaba 'DO'");
                ParserInstruccion();
            }
        }

        private void ParserExpresion()
        {
            ParserExpresionSimple();

            if (CheckLexema("=") || CheckLexema("<") || CheckLexema(">"))
            {
                Avanzar();
                ParserExpresionSimple();
            }
        }

        private void ParserExpresionSimple()
        {
            ParserTermino();

            while (CheckLexema("+") || CheckLexema("-"))
            {
                Avanzar();
                ParserTermino();
            }
        }

        private void ParserTermino()
        {
            ParserFactor();

            while (CheckLexema("*") || CheckLexema("/"))
            {
                Avanzar();
                ParserFactor();
            }
        }

        private void ParserFactor()
        {
            if (CheckLexema("("))
            {
                Avanzar();
                ParserExpresion();
                MatchLexema(")", "Falta ')'");
            }
            else if (_tokenActual.Tipo == TKN_ID || _tokenActual.Tipo == TKN_ENTERO || _tokenActual.Tipo == TKN_REAL)
            {
                Avanzar();
            }
            else
            {
                throw new Exception($"Error sintáctico en linea {_tokenActual.Linea}: Factor inválido. Encontrado '{_tokenActual.Lexema}'.");
            }
        }
    }
}



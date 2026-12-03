using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Step3_RebuildCalculator.Service.Impl
{
	public class MyCalculatorImpl : ICalculator
	{
		public decimal Calculate(string expr)
		{
			var expressionParser = new ExpressionParser(expr);
			return expressionParser.Parse(expr);
		}
	}
	public sealed class ExpressionParser
	{
		private readonly Tokenizer _tokenizer;
		private Token _current;
		public ExpressionParser(string expr)
		{
			_tokenizer = new Tokenizer(expr);
			_current = _tokenizer.Next();
		}
		private void Advance()=>_current = _tokenizer.Next();
		public decimal Parse(string expr)
		{
			decimal value = ParseExpr();
			if(_current.Type != TokenType.End)
				throw new FormatException($"表达式末尾存在多余内容：{_current.Type}");
			return value;
		}
		private decimal ParseExpr()
		{
			decimal left = ParseTerm();
			while(_current.Type == TokenType.Plus || _current.Type == TokenType.Minus)
			{
				var op = _current.Type;
				Advance();
				decimal right = ParseTerm();
				left = op == TokenType.Plus ? left + right : left - right;
			}
			return left;
		}
		private decimal ParseTerm()
		{
			decimal left = ParseUnary();
			while (_current.Type == TokenType.Multi	|| _current.Type == TokenType.Divide)
			{
				var op = _current.Type;
				Advance();	
				decimal	 right = ParseUnary();
				if (op == TokenType.Multi) left *= right;
				else
				{
					if(right == 0m)throw new DivideByZeroException("除数为零");
					left/=right;
				}
			}
			return left;
		}
		private decimal ParseUnary()
		{
			if (_current.Type == TokenType.Plus) { Advance();return ParseUnary(); }
			if(_current.Type == TokenType.Minus) { Advance();return -ParseUnary(); }
			return ParsePrimary();
		}
		private decimal ParsePrimary()
		{
			if (_current.Type == TokenType.Number)
			{
				var v = _current.Value;
				Advance();
				return v;
			}
			if(_current.Type == TokenType.LP)
			{
				Advance();
				var v = ParseExpr();
				if(_current.Type != TokenType.RP)
					throw new FormatException("缺少右括号 ')'");
				Advance();
				return v;
			}
			throw new FormatException($"意外的符号：{_current.Type}");
		}
	}
	public sealed class Tokenizer {
		private readonly string _s;
		private int _pos;
		public Tokenizer(string s) => _s = s ?? string.Empty;
		public Token Next()
		{
			while (_pos < _s.Length && char.IsWhiteSpace(_s[_pos])) _pos++;
			if(_pos>=_s.Length)return new Token(TokenType.End,0);
			char c = _s[_pos];
			_pos++;
			switch (c)
			{
				case '+':
					return new Token(TokenType.Plus,0);
				case '-':
					return new Token(TokenType.Minus,0);
				case '*':
					return new Token(TokenType.Multi,0);
				case '/':
					return new Token(TokenType.Divide,0);
				case '(':
					return new Token(TokenType.LP,0);
				case ')':
					return new Token(TokenType.RP,0);
				default:
					break;
			}
			if(char.IsDigit(c) || c == '.')
			{
				int start = _pos - 1;
				while(_pos < _s.Length && (char.IsDigit( _s[_pos]) || _s[_pos] == '.')) _pos++;
				var text = _s.Substring(start,_pos - start);
				if(!decimal.TryParse(text,NumberStyles.Number,CultureInfo.InvariantCulture,out var v)) 
				{
					throw new FormatException($"无效的数字：\"{text}\"（位置 {start}）");
				}
				return new Token(TokenType.Number, v);
			}
			throw new FormatException($"非法字符：\"{c}\"（位置 {_pos - 1}）");
		}
	
	}
	public enum TokenType
	{
		Number,
		Plus,
		Minus,
		Multi,
		Divide,
		RP,
		LP,
		End
	}
	public struct Token
	{
		public TokenType Type;
		public decimal Value;
		public Token(TokenType type, decimal value) {
			Type = type;
			Value = value;
		}
	}
}

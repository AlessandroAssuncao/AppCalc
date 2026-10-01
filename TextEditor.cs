using System;
using System.Diagnostics;

namespace AppCalc
{
	public class TextEditor
	{
		public static void Open()
		{

		}

		public static void Create()
		{
			Console.Clear();
			Console.WriteLine("Digite o texto aqui");
			Console.WriteLine("-------------------");
			string text = "";

			do
			{
				text += Console.ReadLine();
				text += Environment.NewLine;
			}
			while (Console.ReadKey().Key != ConsoleKey.Escape);

			Console.WriteLine(text);
		}
	}
}
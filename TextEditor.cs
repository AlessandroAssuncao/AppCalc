using System;
using System.Diagnostics;
using System.IO;

namespace AppCalc
{
	public class TextEditor
	{
		public static void Open()
		{
			Console.Clear();
			Console.WriteLine("Qual o caminho do arquivo?");
			var path = Console.ReadLine();

			using (var file = new StreamReader(path))
			{
				string text = file.ReadToEnd();
				Console.WriteLine(text);
			}

			Console.WriteLine("");
			Console.ReadLine();
		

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

			Save(text);
		}

		public static void Save(string text)
		{
			Console.Clear();
			Console.WriteLine("Qual caminho para salvar o arquivo?");
			var path = Console.ReadLine();

			using (var file = new StreamWriter(path))
			{
				file.Write(text);
			}

			Console.WriteLine($"Arquivo {path} salvo com sucesso!");
			

        }
	}
}
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24f_mátrix
{
	internal class Program
	{

		static (int[,], int, int) Beolvas(string fajlnev)
		{
			StreamReader sr = new StreamReader(fajlnev, Encoding.UTF8);

			List<int[]> tlm = new List<int[]>();

			while (!sr.EndOfStream)
			{
				string[] sor = sr.ReadLine().Split('\t');
				int[] szamsor = new int[sor.Length];
				for (int j = 0; j < sor.Length; j++)
				{
					szamsor[j] = int.Parse(sor[j]);
				}
				tlm.Add(szamsor);
				//tlm.Add(sr.ReadLine().Split('\t').Select(int.Parse).ToArray());
			}
			int N = tlm.Count;
			int M = tlm[0].Length;

			int[,] matrix = new int[N, M];

			for (int i = 0; i < N; i++)
			{
				for (int j = 0; j < M; j++)
				{
					matrix[i, j] = tlm[i][j];
				}
			}


			return (matrix, N, M);
		}

		static int Sum(int[,] matrix, int N, int M)
		{
			int sum = 0;

			for (int i = 0; i < N; i++)
			{
				for (int j = 0; j < M; j++)
				{
					sum += matrix[i, j];
				}
			}

			return sum;
		}
		static void Main(string[] args)
		{

			(int[,] m, int N, int M ) = Beolvas("message.txt");
	
			Console.WriteLine(Sum(m, N, M));
			//matrix[5, 6] = 8;

			string s = "2347896523";

			Console.WriteLine(int.Parse(s[6].ToString()));

		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Практическая_работа__13
{
    public static class CountClass
    {
        public static int Sumary(int K,int [,] matr)
        {
            int sum = 0;
            if (matr == null)
            {
                throw new Exception("Матрицы не существует");
            }
            else if (K > matr.GetLength(1) && K <= 0)
            {
                throw new IndexOutOfRangeException("Номер стобца выходит за пределы матрицы");
            }
            for (int i = 0; i < matr.GetLength(0); i++)
            {
                for (int j = 0; j < matr.GetLength(1); j++)
                {
                    if (j == K) sum += matr[i, j];
                }
            }
            return sum;
        }
        public static int Multiplication(int K, int[,] matr)
        {
            int mult = 1;
            if (matr == null)
            {
                throw new Exception("Матрицы не существует");
            }
            else if (K > matr.GetLength(1) && K <= 0)
            {
                throw new IndexOutOfRangeException("Номер стобца выходит за пределы матрицы");
            }
            for (int i = 0; i < matr.GetLength(0); i++)
            {
                for (int j = 0; j < matr.GetLength(1); j++)
                {
                    if (j == K) mult = mult * matr[i, j];
                }
            }
            return mult;
        }
    }
}

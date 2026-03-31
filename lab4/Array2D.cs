using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    class Array2D
    {
        public int[,] Data;

        public Array2D(int[,] arr)
        {
            Data = arr;
        }

        public int SumSecondRow()
        {
            return Data[1, 0] + Data[1, 1];
        }

        public int ProductFifthColumn()
        {
            return Data[0, 4] * Data[1, 4];
        }

        public string Print()
        {
            string result = "";

            for (int i = 0; i < Data.GetLength(0); i++)
            {
                for (int j = 0; j < Data.GetLength(1); j++)
                    result += Data[i, j] + "\t";

                result += Environment.NewLine;
            }

            return result;
        }
    }
}
    


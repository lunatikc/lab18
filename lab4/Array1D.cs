using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    class Array1D
    {
            public double[] Data;

            public Array1D(double[] arr)
            {
                Data = arr;
            }

            public double MaxAbs()
            {
                double max = Data[0];
                foreach (double x in Data)
                {
                    if (Math.Abs(x) > Math.Abs(max))
                        max = x;
                }
                return max;
            }

            public double SumBetweenPositives()
            {
                int first = -1, second = -1;

                for (int i = 0; i < Data.Length; i++)
                {
                    if (Data[i] > 0)
                    {
                        if (first == -1)
                            first = i;
                        else
                        {
                            second = i;
                            break;
                        }
                    }
                }

                double sum = 0;

                if (first != -1 && second != -1)
                {
                    for (int i = first + 1; i < second; i++)
                        sum += Data[i];
                }

                return sum;
            }

            public double[] MoveZerosToEnd()
            {
                return Data.Where(x => x != 0)
                           .Concat(Data.Where(x => x == 0))
                           .ToArray();
            }
        }
    }


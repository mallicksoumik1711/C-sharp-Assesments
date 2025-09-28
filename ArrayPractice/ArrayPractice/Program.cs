using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayPractice
{
    internal class Program
    {
        public int sumOfNums(int[] nums)
        {
            int sum = 0;
            for(int i=0; i<nums.Length; i++)
            {
                sum += nums[i];
            }
            return sum;
        }
        public int avgOfNums(int[] nums)
        {
            int avg = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                avg += nums[i];
            }
            return avg/nums.Length;
        }

        public int maxiOfNums(int[] nums)
        {
            int maxi = -1;
            for(int i=0; i<nums.Length; i++)
            {
                if (nums[i] > maxi)
                {
                    maxi = nums[i];
                }
            }
            return maxi;
        }

        public int sumOfMatrice(int[,] matrice)
        {
            int sum = 0;
            foreach(int i in matrice)
            {
                sum += i;
            }
            return sum;
        }

        public void columnWiseSum(int[,] matrice)
        {
            int row = matrice.GetLength(0);
            int col = matrice.GetLength(1);
            for(int i=0; i<col; i++)
            {
                int sum = 0;
                for(int j=0; j<row; j++)
                {
                    sum += matrice[j, i];
                }
                Console.WriteLine(sum);
            }
        }

        public void rowWiseSum(int[,] matrice)
        {
            int row = matrice.GetLength(0);
            int col = matrice.GetLength(1);
            for (int i = 0; i < row; i++)
            {
                int sum = 0;
                for (int j = 0; j < col; j++)
                {
                    sum += matrice[i, j];
                }
                Console.WriteLine(sum);
            }
        }
        static void Main(string[] args)
        {
            int[] nums = { 1, 2, 3, 4, 5 };
            Program pg = new Program();
            Console.WriteLine(pg.sumOfNums(nums));
            Console.WriteLine(pg.avgOfNums(nums));
            Console.WriteLine("");

            int[,] matrice =
            {
                {1,2,3 },{4,5,6 },{7,8,9}
            };
            Console.WriteLine(pg.sumOfMatrice(matrice));
            Console.WriteLine("");

            Console.WriteLine(pg.maxiOfNums(nums));
            Console.WriteLine("");

            pg.columnWiseSum(matrice);
            Console.WriteLine("");

            pg.rowWiseSum(matrice);
            Console.ReadLine();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp51
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            
            Vote[] votes = new Vote[10]
            {
                new Vote(3, 7, 8),
                new Vote(4, 30, 10),
                new Vote(5, 10, 11),
                new Vote(30, 11, 12),
                new Vote(8, 30, 13),
                new Vote(6, 12, 14),
                new Vote(7, 13, 14),
                new Vote(30, 13, 14),
                new Vote(8, 6, 10),
                new Vote(9, 6, 11)

            };
            Winner(votes);
        }
        public static void Winner(Vote[] votes)
        {
            int[] arr = new int[31];
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = 0;
            }
            
            for (int i=1;i<votes.Length; i++)
            {
              
                arr[votes[i].Get_First()] = +10;
                arr[votes[i].Get_Second()] = +6;
                arr[votes[i].Get_Third()] = +3;


            }
            int Max = 0;
            for(int i=1;i<arr.Length;i++)
            {
                if(arr[i] > Max)
                {
                    Max = i;
                }
            }
            Console.WriteLine(Max);
        }

    }
}

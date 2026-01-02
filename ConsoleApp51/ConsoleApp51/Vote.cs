using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp51
{
    internal class Vote
    {
        private int first;
        private int second;
        private int third;  
        
        public Vote (int first, int second, int third)
        {
            this.first = first;
            this.second = second;
            this.third = third;
        }
        public int Get_First() { return first; }
        public int Get_Second() { return second; }
        public int Get_Third() { return third; }
    }
}

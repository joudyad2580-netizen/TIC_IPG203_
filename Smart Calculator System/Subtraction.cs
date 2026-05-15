using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Calculator_System
{
    class Subtraction : Operation
    {
        public Subtraction() : base("-")
        {
        }

        public override double Calculate(double x , double y )
        {
            return x - y;
        }
    }

}

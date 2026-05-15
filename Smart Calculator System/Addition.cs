using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Calculator_System
{
    class Addition : Operation
    {
        public Addition() : base("+")
        {
        }

        public override double Calculate(double x, double y)
        {
            return x + y;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Calculator_System
{
    class Division : Operation
    {
        public Division() : base("/")
        {
        }

        public override double Calculate(double x , double y )
        {
            if (x == 0)
            {
                throw new DivideByZeroException("لا يمكن القسمة على صفر");
            }
            return x / y ;
        }
    }
}

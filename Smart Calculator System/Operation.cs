using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Calculator_System
{
    abstract class Operation : Calculator
    {
        private string operationame;
        public string Operationame
        {
            get { return operationame; }
            set { operationame = value; }
        }
        public Operation( string name )
        {
            Operationame = name;
        }   

        public abstract double Calculate(double x, double y);
    }
}

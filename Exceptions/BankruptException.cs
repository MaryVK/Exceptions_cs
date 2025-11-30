using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions
{
   public class BankruptException : ApplicationException
    {
        public BankruptException(string message) : base(message) { }
    }
}

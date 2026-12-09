using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week12Day01IneritanceDemo01
{   // private, public, protected
    // internal - means it is available under the same assembly  .proj file, .exe or .dll
    internal interface IChargable
    {
        void Charge();   // class implementing IChargeable will provide the defination for Charge method
                         
    }
}

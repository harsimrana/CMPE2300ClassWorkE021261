using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week12Day01IneritanceDemo01
{
    internal interface INavigable
    {
        // default Access modifier is public in case of interface
        void Navigate(string destination);
    }
}

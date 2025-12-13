using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace jhjjj_lkdkkg
{
    internal class Builder : Human
    {
        protected int Experience { set; get; }
        public Builder : Human (int age, string name, int experience)
        {
            experience = Experience;
        }
        
        
        
    }
}

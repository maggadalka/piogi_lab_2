using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace piogi_lab_2
{
    // обычный враг
    public class CNormalEnemy : CEnemy
    {
        public CNormalEnemy(string name, BigNumber baseLife, BigNumber gold)
            : base(name, baseLife, gold)
        {
        }
    }
}

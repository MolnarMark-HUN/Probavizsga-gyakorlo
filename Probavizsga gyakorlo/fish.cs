using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Probavizsga_gyakorlo
{
    public class fish
    {
        public int id { get; set; }
        public string name { get; set; }
        public double weight { get; set; }
        public fish(string name,double weight)
        {
            this.name = name;
            this.weight = weight;
        }
    }
}

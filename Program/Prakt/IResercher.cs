using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    public interface IResearcher
    {
             string ResearchField { get; set; }
             string this[int index] { get; }
             void Investigate();
             void Invent();
        }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UsageCollections
{
    public class Etudiant
    {
        public int No { get; set; }
        public string Nom { get; set; }
        public string PréNom { get; set; }
        public double NoteCC { get; set; }
        public double NoteDevoir { get; set; }
        public double Moyenne => NoteCC * 0.33 + NoteDevoir * 0.67;
    }

}

using System;
using System.Collections.Generic;
using System.Text;

namespace ExceptionTest
{
    class FugtighedsMåling
    {
        private string _sted;

        public string Sted
        {
            get
            {
               return _sted;
            }
            set
            {
                if (value.Length<2) throw new Exception("Sted skal være på minimum 2 karakterer!");
                _sted = value;
            }
        }

        public double LuftFugtighed { get; set; }


    }
}

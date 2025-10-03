using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nomina.Clases
{ 
    internal class BaseDatosJson
    {
        //Atributos
        public decimal pagaNormal{ get; set; }
        public decimal pagaDoble{ get; set; }
        public decimal pagaOvertime { get; set; }
        public bool guardado { get; set; }

        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        //Constructores
        public BaseDatosJson()//Constructor vacio
        {
            pagaNormal = 0;
            pagaDoble = 0;
            pagaOvertime = 0;
            guardado = true;
        }
        public BaseDatosJson(decimal pagaNormal, decimal pagaDoble, decimal pagaOvertime)//Constructor con parametros
        {
            this.pagaNormal = pagaNormal;
            this.pagaDoble = pagaDoble;
            this.pagaOvertime = pagaOvertime;
            guardado = true;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercice
{
    internal class Carro
    {
        private string marca;
        private string color;
        private int modelo;

        public Carro(string pMarca, string pColor, int pModelo)
        {
            this.marca = pMarca;
            this.color = pColor;
            this.modelo = pModelo;
        }

        public string darmarca ()
        { 
            return this.marca;
        }
        public void Cambiarmarca(string pMarca)
        {
            this.marca = pMarca;
        }

        public string darColor()
            
        {
            return this.color; 
        }

        public void CambiarColor(string pColor)
        {
            this.color = pColor;
        }

        public int darModelo()
        {
            return this.modelo;
        }

        public void CambiarModelo(int pModelo)
        {
            this.modelo = pModelo;
        }

        public string informacion()
        {
            return "Soy un"+ this.marca +", modelo "+ this.modelo+", color "+this.color+" ☺";
        }
    }
}

using System;

namespace tarea_auto1
{
    //Clase padre
    internal class Veiculo
    {
        public string Veiculo.Marca;
        public string Modelo;
        public string Color;

        public void Encender()
        {
            // Console.WriteLin (("Veiculo, encendido¨!)
        }        

        public static void Encenderfaroldelantero()
        {
            Console.WriteLine("Faroldelanteroencendido.");
        }

        public void apagar()
        {
            Console.WriteLine("Vehiculo apagado.");
        }

        public void apagra()
        {
            Console.WriteLine("Apagar faroldelantero.");
        }
    }


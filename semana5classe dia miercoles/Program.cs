using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace semana5classe_dia_miercoles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 5; i >0; i--)//i=5 4 3 2 1
            {
                Console.Clear(); //limpiar la consola
                Console.Beep(950, 675);
                Console.WriteLine("║║║"+1+"║║║");
                Thread.Sleep(600);
                

            }                                       
            //Un programa que pida las notas de n alumnos y muestre: el promedio grupal
            //++=1+ +=2 = 2 en 2 , i-- =1- , -=4

            Console.WriteLine("ingrese la cantidad de notas a registrar");
            int cantidad = int.Parse(Console.ReadLine());    //cantidad=4
            int aprobado=0,desaprobado = 0;
            float nota1 = 0;
            
            for (int i = 0; i < cantidad; i++) //repetitiva=iterativa
            {//i=0; 0<3(true);
                
                Console.WriteLine("Ingrese nota: "+(i+1)+" : ");//1 2 3
                float nota = float.Parse(Console.ReadLine());//nota=20
                if (nota >= 11.5 & nota<=20)
                {
                    aprobado++;//aprobados= aprobados+1
                }
                else 
                {
                    desaprobado++;
                }
                nota1 += nota; //nota1 = nota1+20


            }
            Console.WriteLine("el promedio es: "+ nota1/cantidad );
            Console.WriteLine("el n de aprobados:" + aprobado);
            Console.WriteLine("el n de desaprobados:" + desaprobado);
            Console.WriteLine("Fin de algoritmo");



        }
    }
}

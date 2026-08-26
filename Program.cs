/******************************************************************************

Welcome to GDB Online.
  GDB online is an online compiler and debugger tool for C, C++, Python, PHP, Ruby, 
  C#, OCaml, VB, Perl, Swift, Prolog, Javascript, Pascal, COBOL, HTML, CSS, JS
  Code, Compile, Run and Debug online from anywhere in world.

*******************************************************************************/
using System;

class HelloWorld {
    static void Main() {
        double m, cm;
        Console.WriteLine("Ingrese metros:");
        m = double.Parse(Console.ReadLine());
        cm = m * 100;
        Console.WriteLine($"{m:F2} metros equivalen a {cm:F2} centímetros");
        Console.WriteLine();
    }
}

 int edad;
 string nombre;
 string texto;
 
Console.WriteLine("Bienvenido");
Console.WriteLine("Nombre;");
nombre = Console.ReadLine();


 Console.WriteLine("Edad: ");
 edad = Convert.ToInt32(Console.ReadLine());
 
 Console.WriteLine("Hola mi nombre es " + nombre + "y tengo " + Convert.ToString(edad) + "años");

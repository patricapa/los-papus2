using System;

class Program
{
    static void Main()
    {
        const double TIPO_CAMBIO = 3.50;

        double totalBruto = 0;
        string prodMasVendido = "";
        int maxCantidad = 0;

        string prodMasCaro = "";
        double maxPrecioUnit = 0;

        Console.WriteLine("=== REGISTRO DE COMPRA ===");

        while (true)
        {
            Console.Write("Nombre del producto: ");
            string nombre = Console.ReadLine();

            Console.Write("Cantidad: ");
            int cantidad = int.Parse(Console.ReadLine());

            Console.Write("Precio unitario: ");
            double precioUnit = double.Parse(Console.ReadLine());

            totalBruto += cantidad * precioUnit;

            if (cantidad > maxCantidad)
            {
                maxCantidad = cantidad;
                prodMasVendido = nombre;
            }

            if (precioUnit > maxPrecioUnit)
            {
                maxPrecioUnit = precioUnit;
                prodMasCaro = nombre;
            }

            if (!Continuar("¿Desea ingresar otro producto? (S/N): "))
             break;
        }

        double tasaDesc = CalcularDescuento(totalBruto);
        double descuento = totalBruto * tasaDesc;
        double totalNeto = totalBruto - descuento;
        double totalUSD = totalNeto / TIPO_CAMBIO;

        MostrarResumen(totalBruto, descuento, totalNeto, totalUSD, tasaDesc, TIPO_CAMBIO, prodMasVendido, prodMasCaro);
    }


    static string LeerTexto(string mensaje)
    {
        Console.Write(mensaje);
        return Console.ReadLine();
    }

    static int LeerEntero(string mensaje)
    {
        Console.Write(mensaje);
        return int.Parse(Console.ReadLine());
    }

    static double LeerDecimal(string mensaje)
    {
        Console.Write(mensaje);
        return double.Parse(Console.ReadLine());
    }

    static bool Continuar(string mensaje)
    {
        Console.Write(mensaje);
        string r = Console.ReadLine().ToUpper();
        return r == "S";
    }

    static double CalcularDescuento(double total)
    {
        if (total >= 500)
            return 0.10;
        else if (total >= 200)
            return 0.05;
        else
            return 0;
    }

    static void MostrarResumen(double totalBruto, double descuento, double totalNeto, double totalUSD,
                               double tasaDesc, double tipoCambio, string masVendido, string masCaro)
    {
        Console.WriteLine("\n=== RESUMEN DE COMPRA ===");
        Console.WriteLine($"Total antes del descuento: S/ {FormSoles(totalBruto)}");
        Console.WriteLine($"Descuento aplicado ({tasaDesc * 100}%): S/ {FormSoles(descuento)}");
        Console.WriteLine($"Total a pagar (S/): {FormSoles(totalNeto)}");
        Console.WriteLine($"Total en dólares (USD): {totalUSD:F2} (TC: {tipoCambio})");
        Console.WriteLine($"Producto más vendido: {masVendido}");
        Console.WriteLine($"Producto más caro: {masCaro}");
    }

    static string FormSoles(double monto)
    {
        return monto.ToString("0");
    }
}
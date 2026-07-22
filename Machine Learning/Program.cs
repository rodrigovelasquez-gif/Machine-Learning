using System;

namespace DataVisionAnalytics
{
    // Estructura para agrupar los datos de un Dataset
    struct Dataset
    {
        public string Codigo;
        public string Nombre;
        public string Area;
        public int CantidadRegistros;
        public int CantidadVariables;
        public string TipoAprendizaje;
        public string Estado;
    }

    class Program
    {
        // Constante para el límite máximo exigido
        const int MAX_DATASETS = 100;

        static void Main(string[] args)
        {
            Dataset[] datasets = new Dataset[MAX_DATASETS];
            int contadorDatasets = 0;
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("====================================================");
                Console.WriteLine("    DATAVISION ANALYTICS - GESTIÓN DE DATASETS");
                Console.WriteLine("====================================================");
                Console.WriteLine("1. Registrar un dataset");
                Console.WriteLine("2. Consultar dataset por código");
                Console.WriteLine("3. Actualizar estado de un dataset");
                Console.WriteLine("4. Listar todos los datasets");
                Console.WriteLine("5. Buscar datasets por área de aplicación");
                Console.WriteLine("6. Mostrar estadísticas generales");
                Console.WriteLine("7. Salir");
                Console.WriteLine("====================================================");
                Console.Write("Seleccione una opción (1-7): ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = 0;
                }

                Console.Clear();
                switch (opcion)
                {
                    case 1:
                        RegistrarDataset(datasets, ref contadorDatasets);
                        break;
                    case 2:
                        ConsultarDataset(datasets, contadorDatasets);
                        break;
                    case 3:
                        ActualizarEstado(datasets, contadorDatasets);
                        break;
                    case 4:
                        ListarDatasets(datasets, contadorDatasets);
                        break;
                    case 5:
                        BuscarPorArea(datasets, contadorDatasets);
                        break;
                    case 6:
                        MostrarEstadisticas(datasets, contadorDatasets);
                        break;
                    case 7:
                        Console.WriteLine("Saliendo del sistema...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Presione cualquier tecla para continuar.");
                        break;
                }

                if (opcion != 7)
                {
                    Console.WriteLine("\nPresione cualquier tecla para regresar al menú principal...");
                    Console.ReadKey();
                }

            } while (opcion != 7);
        }

        // 1. REGISTRAR DATASET
        static void RegistrarDataset(Dataset[] datasets, ref int contador)
        {
            Console.WriteLine("--- REGISTRAR NUEVO DATASET ---");

            if (contador >= MAX_DATASETS)
            {
                Console.WriteLine("Error: Se ha alcanzado la capacidad máxima del sistema (100 datasets).");
                return;
            }

            string codigo;
            do
            {
                Console.Write("Código del dataset: ");
                codigo = Console.ReadLine().Trim();

                if (string.IsNullOrEmpty(codigo))
                {
                    Console.WriteLine("El código no puede estar vacío.");
                }
                else if (BuscarIndicePorCodigo(datasets, contador, codigo) != -1)
                {
                    Console.WriteLine("Error: Ya existe un dataset con ese código. Ingrese uno diferente.");
                    codigo = "";
                }
            } while (string.IsNullOrEmpty(codigo));

            Console.Write("Nombre del dataset: ");
            string nombre = Console.ReadLine().Trim();

            Console.Write("Área de aplicación (Salud, Finanzas, Educación, Agricultura, etc.): ");
            string area = Console.ReadLine().Trim();

            int registros = LeerEnteroPositivo("Cantidad de registros: ");
            int variables = LeerEnteroPositivo("Cantidad de variables (features): ");

            // Seleccionar tipo de aprendizaje
            string tipoAprendizaje = "";
            Console.WriteLine("\nTipo de Aprendizaje:");
            Console.WriteLine("1. Supervisado");
            Console.WriteLine("2. No Supervisado");
            Console.WriteLine("3. Reforzamiento");
            int opcTipo = LeerEnteroRango("Seleccione opción (1-3): ", 1, 3);
            switch (opcTipo)
            {
                case 1: tipoAprendizaje = "Supervisado"; break;
                case 2: tipoAprendizaje = "No Supervisado"; break;
                case 3: tipoAprendizaje = "Reforzamiento"; break;
            }

            // Seleccionar estado inicial
            string estado = "";
            Console.WriteLine("\nEstado del Dataset:");
            Console.WriteLine("1. Sin procesar");
            Console.WriteLine("2. En preparación");
            Console.WriteLine("3. Listo para entrenamiento");
            int opcEstado = LeerEnteroRango("Seleccione opción (1-3): ", 1, 3);
            switch (opcEstado)
            {
                case 1: estado = "Sin procesar"; break;
                case 2: estado = "En preparación"; break;
                case 3: estado = "Listo para entrenamiento"; break;
            }

            // Guardar en el arreglo
            datasets[contador].Codigo = codigo;
            datasets[contador].Nombre = nombre;
            datasets[contador].Area = area;
            datasets[contador].CantidadRegistros = registros;
            datasets[contador].CantidadVariables = variables;
            datasets[contador].TipoAprendizaje = tipoAprendizaje;
            datasets[contador].Estado = estado;

            contador++;
            Console.WriteLine("\n¡Dataset registrado exitosamente!");
        }

        // 2. CONSULTAR DATASET
        static void ConsultarDataset(Dataset[] datasets, int contador)
        {
            Console.WriteLine("--- CONSULTAR DATASET ---");
            Console.Write("Ingrese el código del dataset: ");
            string codigo = Console.ReadLine().Trim();

            int idx = BuscarIndicePorCodigo(datasets, contador, codigo);
            if (idx == -1)
            {
                Console.WriteLine("No se encontró ningún dataset con el código ingresado.");
            }
            else
            {
                MostrarDetalleDataset(datasets[idx]);
            }
        }

        // 3. ACTUALIZAR ESTADO
        static void ActualizarEstado(Dataset[] datasets, int contador)
        {
            Console.WriteLine("--- ACTUALIZAR ESTADO DE DATASET ---");
            Console.Write("Ingrese el código del dataset a actualizar: ");
            string codigo = Console.ReadLine().Trim();

            int idx = BuscarIndicePorCodigo(datasets, contador, codigo);
            if (idx == -1)
            {
                Console.WriteLine("No se encontró ningún dataset con el código ingresado.");
                return;
            }

            Console.WriteLine($"\nEstado actual del dataset '{datasets[idx].Nombre}': {datasets[idx].Estado}");
            Console.WriteLine("Seleccione el nuevo estado:");
            Console.WriteLine("1. Sin procesar");
            Console.WriteLine("2. En preparación");
            Console.WriteLine("3. Listo para entrenamiento");

            int opcEstado = LeerEnteroRango("Seleccione opción (1-3): ", 1, 3);
            switch (opcEstado)
            {
                case 1: datasets[idx].Estado = "Sin procesar"; break;
                case 2: datasets[idx].Estado = "En preparación"; break;
                case 3: datasets[idx].Estado = "Listo para entrenamiento"; break;
            }

            Console.WriteLine("\n¡Estado actualizado exitosamente!");
        }

        // 4. LISTAR DATASETS
        static void ListarDatasets(Dataset[] datasets, int contador)
        {
            Console.WriteLine("--- LISTA GENERAL DE DATASETS ---");
            if (contador == 0)
            {
                Console.WriteLine("No hay datasets registrados en el sistema.");
                return;
            }

            for (int i = 0; i < contador; i++)
            {
                Console.WriteLine($"\n[{i + 1}] Código: {datasets[i].Codigo}");
                Console.WriteLine($"    Nombre: {datasets[i].Nombre} | Área: {datasets[i].Area}");
                Console.WriteLine($"    Registros: {datasets[i].CantidadRegistros} | Variables: {datasets[i].CantidadVariables}");
                Console.WriteLine($"    Tipo: {datasets[i].TipoAprendizaje} | Estado: {datasets[i].Estado}");
                Console.WriteLine(new string('-', 50));
            }
        }

        // 5. BUSCAR POR ÁREA DE APLICACIÓN
        static void BuscarPorArea(Dataset[] datasets, int contador)
        {
            Console.WriteLine("--- BUSCAR POR ÁREA DE APLICACIÓN ---");
            if (contador == 0)
            {
                Console.WriteLine("No hay datasets registrados.");
                return;
            }

            Console.Write("Ingrese el área a buscar (ej. Salud, Finanzas, Educación): ");
            string areaBuscada = Console.ReadLine().Trim();

            int encontrados = 0;
            for (int i = 0; i < contador; i++)
            {
                if (datasets[i].Area.Equals(areaBuscada, StringComparison.OrdinalIgnoreCase))
                {
                    encontrados++;
                    Console.WriteLine($"\n[{encontrados}] Código: {datasets[i].Codigo} | Nombre: {datasets[i].Nombre}");
                    Console.WriteLine($"    Registros: {datasets[i].CantidadRegistros} | Variables: {datasets[i].CantidadVariables}");
                    Console.WriteLine($"    Tipo: {datasets[i].TipoAprendizaje} | Estado: {datasets[i].Estado}");
                }
            }

            if (encontrados == 0)
            {
                Console.WriteLine($"No se encontraron datasets pertenecientes al área '{areaBuscada}'.");
            }
            else
            {
                Console.WriteLine($"\nTotal encontrados en el área '{areaBuscada}': {encontrados}");
            }
        }

        // 6. MOSTRAR ESTADÍSTICAS
        static void MostrarEstadisticas(Dataset[] datasets, int contador)
        {
            Console.WriteLine("--- ESTADÍSTICAS DEL SISTEMA ---");
            if (contador == 0)
            {
                Console.WriteLine("No hay suficientes datos registrados para generar estadísticas.");
                return;
            }

            int countSupervisado = 0;
            int countNoSupervisado = 0;
            int countReforzamiento = 0;
            int countListos = 0;

            double sumaRegistros = 0;

            int idxMayorRegistros = 0;
            int idxMayorVariables = 0;

            for (int i = 0; i < contador; i++)
            {
                // Conteo por tipo de aprendizaje
                if (datasets[i].TipoAprendizaje == "Supervisado") countSupervisado++;
                else if (datasets[i].TipoAprendizaje == "No Supervisado") countNoSupervisado++;
                else if (datasets[i].TipoAprendizaje == "Reforzamiento") countReforzamiento++;

                // Conteo de listos para entrenamiento
                if (datasets[i].Estado == "Listo para entrenamiento") countListos++;

                // Suma para promedio
                sumaRegistros += datasets[i].CantidadRegistros;

                // Dataset con mayor número de registros
                if (datasets[i].CantidadRegistros > datasets[idxMayorRegistros].CantidadRegistros)
                {
                    idxMayorRegistros = i;
                }

                // Dataset con mayor cantidad de variables
                if (datasets[i].CantidadVariables > datasets[idxMayorVariables].CantidadVariables)
                {
                    idxMayorVariables = i;
                }
            }

            double promedioRegistros = sumaRegistros / contador;

            Console.WriteLine($"• Total de datasets registrados: {contador}");
            Console.WriteLine("• Cantidad por tipo de aprendizaje:");
            Console.WriteLine($"  - Supervisado: {countSupervisado}");
            Console.WriteLine($"  - No Supervisado: {countNoSupervisado}");
            Console.WriteLine($"  - Reforzamiento: {countReforzamiento}");
            Console.WriteLine($"• Promedio de registros por dataset: {promedioRegistros:N2}");
            Console.WriteLine($"• Dataset con mayor número de registros: {datasets[idxMayorRegistros].Nombre} ({datasets[idxMayorRegistros].CantidadRegistros:N0} registros)");
            Console.WriteLine($"• Dataset con mayor cantidad de variables: {datasets[idxMayorVariables].Nombre} ({datasets[idxMayorVariables].CantidadVariables} variables)");
            Console.WriteLine($"• Datasets listos para entrenamiento: {countListos}");
        }

        // FUNCIONES AUXILIARES Y DE VALIDACIÓN

        static int BuscarIndicePorCodigo(Dataset[] datasets, int contador, string codigo)
        {
            for (int i = 0; i < contador; i++)
            {
                if (datasets[i].Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }

        static void MostrarDetalleDataset(Dataset d)
        {
            Console.WriteLine("\n----------------------------------------------------");
            Console.WriteLine($"Código:                 {d.Codigo}");
            Console.WriteLine($"Nombre:                 {d.Nombre}");
            Console.WriteLine($"Área de aplicación:     {d.Area}");
            Console.WriteLine($"Cantidad de registros:  {d.CantidadRegistros:N0}");
            Console.WriteLine($"Cantidad de variables:  {d.CantidadVariables}");
            Console.WriteLine($"Tipo de aprendizaje:    {d.TipoAprendizaje}");
            Console.WriteLine($"Estado actual:          {d.Estado}");
            Console.WriteLine("----------------------------------------------------");
        }

        static int LeerEnteroPositivo(string mensaje)
        {
            int valor;
            do
            {
                Console.Write(mensaje);
                if (!int.TryParse(Console.ReadLine(), out valor) || valor < 0)
                {
                    Console.WriteLine("Por favor, ingrese un número entero positivo válido.");
                    valor = -1;
                }
            } while (valor < 0);
            return valor;
        }

        static int LeerEnteroRango(string mensaje, int min, int max)
        {
            int valor;
            do
            {
                Console.Write(mensaje);
                if (!int.TryParse(Console.ReadLine(), out valor) || valor < min || valor > max)
                {
                    Console.WriteLine($"Opción inválida. Ingrese un valor entre {min} y {max}.");
                    valor = -1;
                }
            } while (valor < min || valor > max);
            return valor;
        }
    }
}
/*
                                                                                                                                                                          
▄█████ ▄████▄ ███  ██ ██  ██ ██████ █████▄  ▄█████ ██ ▄████▄ ███  ██   ████▄  ██████ 
██     ██  ██ ██ ▀▄██ ██▄▄██ ██▄▄   ██▄▄██▄ ▀▀▀▄▄▄ ██ ██  ██ ██ ▀▄██   ██  ██ ██▄▄   
▀█████ ▀████▀ ██   ██  ▀██▀  ██▄▄▄▄ ██   ██ █████▀ ██ ▀████▀ ██   ██   ████▀  ██▄▄▄▄ 

██████ ██ █████▄ ▄████▄ ▄█████   ████▄  ██████   ████▄  ▄████▄ ██████ ▄████▄ ▄█████
  ██   ██ ██▄▄█▀ ██  ██ ▀▀▀▄▄▄   ██  ██ ██▄▄     ██  ██ ██▄▄██   ██   ██  ██ ▀▀▀▄▄▄
  ██   ██ ██     ▀████▀ █████▀   ████▀  ██▄▄▄▄   ████▀  ██  ██   ██   ▀████▀ █████▀                                                                                                                                                                     

 CONVERSIÓN IMPLÍCITA:
 Ocurre automáticamente cuando se convierte un tipo de dato a otro sin pérdida de información.
 Generalmente, se da al convertir tipos de datos más pequeños a tipos más grandes.
 Casos comunes:
*/

int numeroEntero = 123;

// Conversión implícita de int a long (64-bit)
long numeroGrande = numeroEntero;

float numeroFlotante = 3.14f;

// Conversión implícita de float a double (mayor precisión)
double numeroDoble = numeroFlotante;

// Conversión implícita de char a int (valor Unicode)
char caracter = 'A';
int valorUnicode = caracter;

Console.WriteLine(@$"Int: {numeroEntero}     ----  Long: {numeroGrande}
Float: {numeroFlotante}  ----  Double: {numeroDoble}
Caracter: {caracter}  ----  Valor unicode: {valorUnicode}");

/*
 CONVERSIÓN EXPLÍCITA:
 Requiere una conversión manual utilizando un "casting" o métodos de conversión.
 Existe la posibilidad de pérdida de información y excepciones.
 Casos comunes:
*/

double precio = 156.99;

// Casting explícito a int.
// ADVERTENCIA: Se pierden los decimales (truncamiento), no se redondea.
int precioEntero = (int)precio;

Console.WriteLine(precioEntero); // Salida: 156

int numeroLong = 300;
// Casting a byte (máz valor 255). Esto causará desbordamiento silencioso
// a menos que se use un bloque 'checked'.
byte numeroPequeno = (byte)numeroLong;

Console.WriteLine(numeroPequeno); // Salida: 44 (resultado del desbordamiento)


/*
CONVERSIÓN CON CLASES AUXILIARES:
Cuando no se puede hacer un cast directo (por ejemplo, entre string y int), se utilizan métodos auxiliares.

SYSTEM.CONVERT:
Convierte un tipo base en otro tipo base.
Maneja null devolviendo el valor por defecto (ej. 0 para int)

ToInt32(valor)	Convierte a int
ToDouble(valor)	Convierte a double
ToDecimal(valor)	Convierte a decimal
ToBoolean(valor)	Convierte a bool
ToString(valor)	Convierte a string
ToDateTime(valor)	Convierte a DateTime


  Conversión de entero a cadena */
int numero = 123;
string texto = Convert.ToString(numero);
Console.WriteLine($"Entero a cadena: {texto}");

// Conversión de cadena a entero
string cadenaNumero = "456";
int numeroConvertido = Convert.ToInt32(cadenaNumero);
Console.WriteLine($"Cadena a entero: {numeroConvertido}");

// Conversión de decimal a double
decimal valorDecimal = 12.34m;
double valorDouble = Convert.ToDouble(valorDecimal);
Console.WriteLine($"Decimal a double: {valorDouble}");

// Conversión de booleano a entero
bool esVerdadero = true;
int boolAEntero = Convert.ToInt32(esVerdadero);
Console.WriteLine($"Booleano a entero: {boolAEntero}");

// Manejo de null (devuelve 0 o valor por defecto)
string valorNulo = null;
int desdeNull = Convert.ToInt32(valorNulo);
Console.WriteLine($"Null a entero: {desdeNull}");

/*
PARSE:
Convierte una cadena a un tipo de dato específico compatible.
Lanza FormatException si la cadena no tiene el formato correcto o ArgumentNullException si es null.
*/
string cadena = "2026";
int parseEntero = int.Parse(cadena); // Funciona
// int error = int.Parse("hola"); // Lanza System.FormatException
double parseDouble = double.Parse("3.14159");
DateTime parseFecha = DateTime.Parse("2024-12-31");
bool parseBool = bool.Parse("true");
Console.WriteLine(@$"Parse entero: {parseEntero}
Parse double: {parseDouble}
Parse fecha: {parseFecha}
Parse bool: {parseBool}");

/*
TRYPARSE:
Similar a Parse, pero devuelve un valor booleano que indica si la conversión fue exitosa o no.
No lanza excepciones, lo que lo hace más seguro para entradas no confiables.
Es el estándar recomendado para validar inputs de usuario.
*/
string entradaUsuario = "789.90";
if (double.TryParse(entradaUsuario, out double resultadoEntero))
{
    Console.WriteLine($"Conversión exitosa: {resultadoEntero}");
}
else
{
    Console.WriteLine("Conversión fallida.");
}
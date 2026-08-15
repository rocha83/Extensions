# Rochas.Extensions

[English](#english) | [Português](#português) | [Español](#español) | [Deutsch](#deutsch) | [Français](#français)

---

## English

Rochas.Extensions is a lightweight collection of extension methods for .NET native types. It targets **.NET Standard 2.1**, so it works on modern .NET, .NET Core and .NET Framework runtimes.

The library adds practical helpers to strings, numbers, objects, byte arrays and exceptions, reducing boilerplate for common tasks such as text normalization, serialization, numeric parsing, object comparison and runtime code execution.

### Installation

Install the package from NuGet:

```bash
dotnet add package Rochas.Extensions
```

### What's included

**String manipulation and normalization**

- `FilterSpecialChars()` - removes accents and replaces special characters with spaces
- `RemoveTextConnectives()` - removes stop words from a text
- `Tokenize()` - splits text into meaningful tokens (accents removed, stop words filtered out)
- `ToNormalizedDescription()` - normalizes multiline descriptions
- `HasNumber()` - checks whether the string contains digits
- `GetCustomHashCode()` - computes a stable FNV-1a 32-bit hash
- `IsCPFOrCNPJ()` - validates Brazilian CPF or CNPJ documents

**Serialization**

- `ToJson()` / `FromJson<T>()` - JSON serialization/deserialization using System.Text.Json
- `ToXML()` / `FromXML<T>()` - XML serialization/deserialization
- `FromBase64String()` - decodes a Base64 string into bytes
- `ToByteArray()` - converts a string into bytes
- `ToNewString()`, `ToNewBase64String()`, `ToNewHexString()` - byte array conversions

**Numeric extensions**

- `IsNumeric()` - checks whether a value can be parsed as a number (handles decimal and thousand separators)
- `IsMonetaryValue()` - checks whether a value represents a monetary amount
- `ToInt()` - rounds a double to the nearest integer
- `ToCultureString()` - formats a decimal using a specific culture
- `ToInFullText()` - writes a decimal amount in full (Portuguese)
- `ToPhoneNumber()` - formats a long number as a Brazilian phone number

**Object helpers**

- `Clone<T>()` - deep-clones an object through a JSON round-trip
- `GetDiff()` - returns only the properties that changed between two objects
- `DumpToJson()` / `DumpToXML()` - writes an object to a file
- `ToHttpContent()` - wraps an object as JSON HTTP content

**Exceptions**

- `GetResume()` - summarizes an exception (message, stack trace, inner exception) into an `ExceptionResume`

**Compression**

- `Zip()` / `UnZip()` - compresses and decompresses text using GZip (Base64 encoded)

**Runtime code execution**

- `ExecuteAsSourceCode()` - compiles and runs C# source code at runtime, with a timeout and restriction to allowed types

### Examples

```csharp
var tokens = "A ida do homem à lua".Tokenize();
// => ["homem", "lua"]

var cleaned = "Ação é fácil".FilterSpecialChars();
// => "acao e facil"
```

```csharp
var payload = new Payload { Name = "Teste", Value = 42 };

var json = payload.ToJson();            // JSON serialization
var back = json.FromJson<Payload>();    // JSON deserialization
```

```csharp
var isNumber = "1.234,56".IsNumeric();  // true (pt-BR style)
var diff = original.GetDiff(changed);   // only the changed properties
var clone = original.Clone<Payload>();  // deep copy
```

```csharp
var resume = exception.GetResume();
Console.WriteLine(resume.Message);      // main message
Console.WriteLine(resume.ChildMessage); // inner exception message
```

```csharp
var globals = new ScriptGlobals { Value = 10 };
var result = await "Value * 2".ExecuteAsSourceCode(globals, new[] { typeof(ScriptGlobals) });
// => 20
```

### License

Licensed under the GNU General Public License v2.0. See the LICENSE file for details.

## Português

Rochas.Extensions é um conjunto leve de métodos de extensão para os tipos nativos do .NET. Ele tem como alvo o **.NET Standard 2.1**, portanto funciona nos runtimes modernos do .NET, .NET Core e .NET Framework.

A biblioteca oferece utilitários práticos para strings, números, objetos, arrays de bytes e exceções, reduzindo código repetitivo em tarefas comuns como normalização de texto, serialização, parsing numérico, comparação de objetos e execução de código em tempo de execução.

### Instalação

Instale o pacote pelo NuGet:

```bash
dotnet add package Rochas.Extensions
```

### O que está incluído

**Manipulação e normalização de strings**

- `FilterSpecialChars()` - remove acentos e substitui caracteres especiais por espaços
- `RemoveTextConnectives()` - remove palavras de ligação (stopwords) de um texto
- `Tokenize()` - divide o texto em tokens significativos (sem acentos e sem stopwords)
- `ToNormalizedDescription()` - normaliza descrições com múltiplas linhas
- `HasNumber()` - verifica se a string contém dígitos
- `GetCustomHashCode()` - calcula um hash estável FNV-1a de 32 bits
- `IsCPFOrCNPJ()` - valida documentos brasileiros CPF ou CNPJ

**Serialização**

- `ToJson()` / `FromJson<T>()` - serialização/desserialização JSON com System.Text.Json
- `ToXML()` / `FromXML<T>()` - serialização/desserialização XML
- `FromBase64String()` - decodifica uma string Base64 em bytes
- `ToByteArray()` - converte uma string em bytes
- `ToNewString()`, `ToNewBase64String()`, `ToNewHexString()` - conversões de arrays de bytes

**Extensões numéricas**

- `IsNumeric()` - verifica se um valor pode ser interpretado como número (lida com separadores decimais e de milhar)
- `IsMonetaryValue()` - verifica se um valor representa um valor monetário
- `ToInt()` - arredonda um double para o inteiro mais próximo
- `ToCultureString()` - formata um decimal usando uma cultura específica
- `ToInFullText()` - escreve um valor decimal por extenso (em português)
- `ToPhoneNumber()` - formata um número longo como telefone brasileiro

**Helpers de objetos**

- `Clone<T>()` - clona profundamente um objeto via round-trip JSON
- `GetDiff()` - retorna apenas as propriedades que mudaram entre dois objetos
- `DumpToJson()` / `DumpToXML()` - grava um objeto em um arquivo
- `ToHttpContent()` - encapsula um objeto como conteúdo HTTP JSON

**Exceções**

- `GetResume()` - resume uma exceção (mensagem, stack trace, exceção interna) em um `ExceptionResume`

**Compressão**

- `Zip()` / `UnZip()` - comprime e descomprime texto usando GZip (codificado em Base64)

**Execução de código em tempo de execução**

- `ExecuteAsSourceCode()` - compila e executa código-fonte C# em tempo de execução, com timeout e restrição de tipos permitidos

### Exemplos

```csharp
var tokens = "A ida do homem à lua".Tokenize();
// => ["homem", "lua"]

var cleaned = "Ação é fácil".FilterSpecialChars();
// => "acao e facil"
```

```csharp
var payload = new Payload { Name = "Teste", Value = 42 };

var json = payload.ToJson();            // JSON serialization
var back = json.FromJson<Payload>();    // JSON deserialization
```

```csharp
var isNumber = "1.234,56".IsNumeric();  // true (pt-BR style)
var diff = original.GetDiff(changed);   // only the changed properties
var clone = original.Clone<Payload>();  // deep copy
```

```csharp
var resume = exception.GetResume();
Console.WriteLine(resume.Message);      // main message
Console.WriteLine(resume.ChildMessage); // inner exception message
```

```csharp
var globals = new ScriptGlobals { Value = 10 };
var result = await "Value * 2".ExecuteAsSourceCode(globals, new[] { typeof(ScriptGlobals) });
// => 20
```

### Licença

Licenciado sob a GNU General Public License v2.0. Consulte o arquivo LICENSE para mais detalhes.

## Español

Rochas.Extensions es un conjunto ligero de métodos de extensión para los tipos nativos de .NET. Está dirigido a **.NET Standard 2.1**, por lo que funciona en los runtimes modernos de .NET, .NET Core y .NET Framework.

La biblioteca añade utilidades prácticas para cadenas, números, objetos, arreglos de bytes y excepciones, reduciendo el código repetitivo en tareas habituales como la normalización de texto, la serialización, el análisis numérico, la comparación de objetos y la ejecución de código en tiempo de ejecución.

### Instalación

Instale el paquete desde NuGet:

```bash
dotnet add package Rochas.Extensions
```

### Lo que incluye

**Manipulación y normalización de cadenas**

- `FilterSpecialChars()` - elimina acentos y reemplaza caracteres especiales por espacios
- `RemoveTextConnectives()` - elimina palabras de enlace (stopwords) de un texto
- `Tokenize()` - divide el texto en tokens significativos (sin acentos y sin stopwords)
- `ToNormalizedDescription()` - normaliza descripciones multilínea
- `HasNumber()` - comprueba si la cadena contiene dígitos
- `GetCustomHashCode()` - calcula un hash estable FNV-1a de 32 bits
- `IsCPFOrCNPJ()` - valida documentos brasileños CPF o CNPJ

**Serialización**

- `ToJson()` / `FromJson<T>()` - serialización/dese serialización JSON con System.Text.Json
- `ToXML()` / `FromXML<T>()` - serialización/deserialización XML
- `FromBase64String()` - decodifica una cadena Base64 en bytes
- `ToByteArray()` - convierte una cadena en bytes
- `ToNewString()`, `ToNewBase64String()`, `ToNewHexString()` - conversiones de arreglos de bytes

**Extensiones numéricas**

- `IsNumeric()` - comprueba si un valor puede interpretarse como número (admite separadores decimales y de miles)
- `IsMonetaryValue()` - comprueba si un valor representa un importe monetario
- `ToInt()` - redondea un double al entero más cercano
- `ToCultureString()` - da formato a un decimal usando una cultura específica
- `ToInFullText()` - escribe un valor decimal en letras (en portugués)
- `ToPhoneNumber()` - da formato a un número largo como teléfono brasileño

**Helpers de objetos**

- `Clone<T>()` - clona en profundidad un objeto mediante un round-trip JSON
- `GetDiff()` - devuelve solo las propiedades que cambiaron entre dos objetos
- `DumpToJson()` / `DumpToXML()` - escribe un objeto en un archivo
- `ToHttpContent()` - envuelve un objeto como contenido HTTP JSON

**Excepciones**

- `GetResume()` - resume una excepción (mensaje, seguimiento de la pila, excepción interna) en un `ExceptionResume`

**Compresión**

- `Zip()` / `UnZip()` - comprime y descomprime texto usando GZip (codificado en Base64)

**Ejecución de código en tiempo de ejecución**

- `ExecuteAsSourceCode()` - compila y ejecuta código fuente de C# en tiempo de ejecución, con tiempo límite y restricción de tipos permitidos

### Ejemplos

```csharp
var tokens = "A ida do homem à lua".Tokenize();
// => ["homem", "lua"]

var cleaned = "Ação é fácil".FilterSpecialChars();
// => "acao e facil"
```

```csharp
var payload = new Payload { Name = "Teste", Value = 42 };

var json = payload.ToJson();            // JSON serialization
var back = json.FromJson<Payload>();    // JSON deserialization
```

```csharp
var isNumber = "1.234,56".IsNumeric();  // true (pt-BR style)
var diff = original.GetDiff(changed);   // only the changed properties
var clone = original.Clone<Payload>();  // deep copy
```

```csharp
var resume = exception.GetResume();
Console.WriteLine(resume.Message);      // main message
Console.WriteLine(resume.ChildMessage); // inner exception message
```

```csharp
var globals = new ScriptGlobals { Value = 10 };
var result = await "Value * 2".ExecuteAsSourceCode(globals, new[] { typeof(ScriptGlobals) });
// => 20
```

### Licencia

Licenciado bajo la GNU General Public License v2.0. Consulte el archivo LICENSE para más detalles.

## Deutsch

Rochas.Extensions ist eine schlanke Sammlung von Erweiterungsmethoden für die nativen Typen von .NET. Sie zielt auf **.NET Standard 2.1** ab und funktioniert daher in den modernen .NET-, .NET-Core- und .NET-Framework-Runtimes.

Die Bibliothek bietet praktische Hilfsmethoden für Zeichenketten, Zahlen, Objekte, Byte-Arrays und Ausnahmen und reduziert Boilerplate-Code bei häufigen Aufgaben wie Textnormalisierung, Serialisierung, numerischem Parsen, Objektvergleich und Codeausführung zur Laufzeit.

### Installation

Installieren Sie das Paket über NuGet:

```bash
dotnet add package Rochas.Extensions
```

### Was enthalten ist

**Zeichenketten-Manipulation und Normalisierung**

- `FilterSpecialChars()` - entfernt Akzente und ersetzt Sonderzeichen durch Leerzeichen
- `RemoveTextConnectives()` - entfernt Stoppwörter aus einem Text
- `Tokenize()` - zerlegt Text in aussagekräftige Tokens (ohne Akzente und Stoppwörter)
- `ToNormalizedDescription()` - normalisiert mehrzeilige Beschreibungen
- `HasNumber()` - prüft, ob die Zeichenkette Ziffern enthält
- `GetCustomHashCode()` - berechnet einen stabilen FNV-1a-Hash mit 32 Bit
- `IsCPFOrCNPJ()` - validiert brasilianische CPF- oder CNPJ-Dokumente

**Serialisierung**

- `ToJson()` / `FromJson<T>()` - JSON-Serialisierung/-Deserialisierung mit System.Text.Json
- `ToXML()` / `FromXML<T>()` - XML-Serialisierung/-Deserialisierung
- `FromBase64String()` - dekodiert eine Base64-Zeichenkette in Bytes
- `ToByteArray()` - konvertiert eine Zeichenkette in Bytes
- `ToNewString()`, `ToNewBase64String()`, `ToNewHexString()` - Konvertierungen von Byte-Arrays

**Numerische Erweiterungen**

- `IsNumeric()` - prüft, ob ein Wert als Zahl geparst werden kann (berücksichtigt Dezimal- und Tausendertrennzeichen)
- `IsMonetaryValue()` - prüft, ob ein Wert einen Geldbetrag darstellt
- `ToInt()` - rundet einen double auf die nächste ganze Zahl
- `ToCultureString()` - formatiert einen decimal mit einer bestimmten Kultur
- `ToInFullText()` - schreibt einen decimal-Betrag ausgeschrieben (auf Portugiesisch)
- `ToPhoneNumber()` - formatiert eine lange Zahl als brasilianische Telefonnummer

**Objekt-Hilfsmethoden**

- `Clone<T>()` - klont ein Objekt tief über einen JSON-Round-Trip
- `GetDiff()` - gibt nur die Eigenschaften zurück, die sich zwischen zwei Objekten geändert haben
- `DumpToJson()` / `DumpToXML()` - schreibt ein Objekt in eine Datei
- `ToHttpContent()` - kapselt ein Objekt als JSON-HTTP-Inhalt

**Ausnahmen**

- `GetResume()` - fasst eine Ausnahme (Meldung, Stack-Trace, innere Ausnahme) in einem `ExceptionResume` zusammen

**Kompression**

- `Zip()` / `UnZip()` - komprimiert und dekomprimiert Text mit GZip (Base64-codiert)

**Codeausführung zur Laufzeit**

- `ExecuteAsSourceCode()` - kompiliert und führt C#-Quellcode zur Laufzeit aus, mit Timeout und Beschränkung auf erlaubte Typen

### Beispiele

```csharp
var tokens = "A ida do homem à lua".Tokenize();
// => ["homem", "lua"]

var cleaned = "Ação é fácil".FilterSpecialChars();
// => "acao e facil"
```

```csharp
var payload = new Payload { Name = "Teste", Value = 42 };

var json = payload.ToJson();            // JSON serialization
var back = json.FromJson<Payload>();    // JSON deserialization
```

```csharp
var isNumber = "1.234,56".IsNumeric();  // true (pt-BR style)
var diff = original.GetDiff(changed);   // only the changed properties
var clone = original.Clone<Payload>();  // deep copy
```

```csharp
var resume = exception.GetResume();
Console.WriteLine(resume.Message);      // main message
Console.WriteLine(resume.ChildMessage); // inner exception message
```

```csharp
var globals = new ScriptGlobals { Value = 10 };
var result = await "Value * 2".ExecuteAsSourceCode(globals, new[] { typeof(ScriptGlobals) });
// => 20
```

### Lizenz

Lizenziert unter der GNU General Public License v2.0. Weitere Details finden Sie in der Datei LICENSE.

## Français

Rochas.Extensions est un ensemble léger de méthodes d'extension pour les types natifs de .NET. Il cible **.NET Standard 2.1**, ce qui lui permet de fonctionner sur les runtimes modernes .NET, .NET Core et .NET Framework.

La bibliothèque ajoute des utilitaires pratiques pour les chaînes, les nombres, les objets, les tableaux d'octets et les exceptions, réduisant le code redondant pour des tâches courantes comme la normalisation de texte, la sérialisation, l'analyse numérique, la comparaison d'objets et l'exécution de code à l'exécution.

### Installation

Installez le package depuis NuGet :

```bash
dotnet add package Rochas.Extensions
```

### Ce qui est inclus

**Manipulation et normalisation de chaînes**

- `FilterSpecialChars()` - supprime les accents et remplace les caractères spéciaux par des espaces
- `RemoveTextConnectives()` - supprime les mots vides (stopwords) d'un texte
- `Tokenize()` - découpe un texte en jetons significatifs (sans accents ni mots vides)
- `ToNormalizedDescription()` - normalise les descriptions sur plusieurs lignes
- `HasNumber()` - vérifie si la chaîne contient des chiffres
- `GetCustomHashCode()` - calcule un hachage FNV-1a stable de 32 bits
- `IsCPFOrCNPJ()` - valide les documents brésiliens CPF ou CNPJ

**Sérialisation**

- `ToJson()` / `FromJson<T>()` - sérialisation/désérialisation JSON avec System.Text.Json
- `ToXML()` / `FromXML<T>()` - sérialisation/désérialisation XML
- `FromBase64String()` - décode une chaîne Base64 en octets
- `ToByteArray()` - convertit une chaîne en octets
- `ToNewString()`, `ToNewBase64String()`, `ToNewHexString()` - conversions de tableaux d'octets

**Extensions numériques**

- `IsNumeric()` - vérifie si une valeur peut être analysée comme un nombre (gère les séparateurs décimaux et de milliers)
- `IsMonetaryValue()` - vérifie si une valeur représente un montant monétaire
- `ToInt()` - arrondit un double à l'entier le plus proche
- `ToCultureString()` - formate un decimal selon une culture spécifique
- `ToInFullText()` - écrit un montant decimal en toutes lettres (en portugais)
- `ToPhoneNumber()` - formate un nombre long comme un numéro de téléphone brésilien

**Aides pour les objets**

- `Clone<T>()` - clone en profondeur un objet via un aller-retour JSON
- `GetDiff()` - renvoie uniquement les propriétés qui ont changé entre deux objets
- `DumpToJson()` / `DumpToXML()` - écrit un objet dans un fichier
- `ToHttpContent()` - encapsule un objet en contenu HTTP JSON

**Exceptions**

- `GetResume()` - résume une exception (message, trace de pile, exception interne) dans un `ExceptionResume`

**Compression**

- `Zip()` / `UnZip()` - compresse et décompresse du texte avec GZip (encodé en Base64)

**Exécution de code à l'exécution**

- `ExecuteAsSourceCode()` - compile et exécute du code source C# à l'exécution, avec délai maximal et restriction des types autorisés

### Exemples

```csharp
var tokens = "A ida do homem à lua".Tokenize();
// => ["homem", "lua"]

var cleaned = "Ação é fácil".FilterSpecialChars();
// => "acao e facil"
```

```csharp
var payload = new Payload { Name = "Teste", Value = 42 };

var json = payload.ToJson();            // JSON serialization
var back = json.FromJson<Payload>();    // JSON deserialization
```

```csharp
var isNumber = "1.234,56".IsNumeric();  // true (pt-BR style)
var diff = original.GetDiff(changed);   // only the changed properties
var clone = original.Clone<Payload>();  // deep copy
```

```csharp
var resume = exception.GetResume();
Console.WriteLine(resume.Message);      // main message
Console.WriteLine(resume.ChildMessage); // inner exception message
```

```csharp
var globals = new ScriptGlobals { Value = 10 };
var result = await "Value * 2".ExecuteAsSourceCode(globals, new[] { typeof(ScriptGlobals) });
// => 20
```

### Licence

Sous licence GNU General Public License v2.0. Consultez le fichier LICENSE pour plus de détails.

# Expressions regulars (Regex) en C#

## Què és un Regex?

Un Regex (expressió regular) és un **patró** que serveix per buscar, validar o manipular text. És com una plantilla que descriu com ha de ser una cadena de text.

Per usar-lo en C#:
```csharp
using System.Text.RegularExpressions;

Regex rg = new Regex("el_meu_patró");
```

---

## Per a què serveix?

- **Validar dades**: emails, telèfons, contrasenyes, noms d'usuari...
- **Buscar informació**: trobar paraules o patrons específics en un text.
- **Extreure dades**: treure números, dates o qualsevol fragment d'un text.
- **Substituir text**: reemplaçar parts d'un text que coincideixen amb un patró.

---

## Caràcters especials

### Ancores (posició)

| Símbol | Significat |
|---|---|
| `^` | Inici de la cadena |
| `$` | Final de la cadena |

### Caràcters

| Símbol | Significat |
|---|---|
| `.` | Qualsevol caràcter (excepte salt de línia) |
| `\d` | Qualsevol dígit (0–9) |
| `\w` | Qualsevol caràcter alfanumèric (lletres, dígits i `_`) |
| `\s` | Qualsevol espai en blanc (espai, tabulador...) |
| `\b` | Límit de paraula (evita coincidències dins d'altres paraules) |
| `[A-Z]` | Qualsevol lletra majúscula |
| `[a-z]` | Qualsevol lletra minúscula |
| `[0-9]` | Qualsevol dígit (equivalent a `\d`) |
| `[abc]` | Un dels caràcters indicats |

### Quantificadors

| Símbol | Significat |
|---|---|
| `*` | 0 o més repeticions |
| `+` | 1 o més repeticions |
| `?` | 0 o 1 repetició (opcional) |
| `{n}` | Exactament n repeticions |
| `{n,m}` | Entre n i m repeticions |
| `{n,}` | Almenys n repeticions |

---

## `IsMatch` vs `Match` vs `Matches`
```csharp
rg.IsMatch("text")   // → true/false. Només valida.
rg.Match("text")     // → Match. Retorna la primera coincidència.
rg.Matches("text")   // → MatchCollection. Retorna totes les coincidències.
```

Utilitza `IsMatch` quan només necessites saber si el patró es compleix. Utilitza `Match` o `Matches` quan necessites accedir al valor trobat.

---

## Grups de captura `( )`

Els parèntesis dins d'un patró defineixen un **grup de captura**: una "pinça" que agafa només la part que ens interessa del resultat.
```csharp
string patternNumbers = @"Score:\s(\d+)";
Match match = rg.Match("Player1 - Score: 2500");

match.Groups[0].Value  // → "Score: 2500"  (tot el match)
match.Groups[1].Value  // → "2500"          (primer grup capturat)
```

Si hi ha dos grups, `Groups[2]` conté el segon:
```csharp
string patternStats = @"(\w+):\s(\d+)";
// Per "HP: 100"
// Groups[1] → "HP"
// Groups[2] → "100"
```

---

## Lookahead `(?=...)`

Un **lookahead positiu** assegura que una condició es compleixi en aquell punt de la cadena, sense consumir caràcters. És com dir "comprova que existeix això a continuació, però no ho incloguis al resultat".

S'utilitza molt per validar contrasenyes amb múltiples requisits:
```csharp
// (?=.*[A-Z])   → ha d'haver-hi almenys una majúscula en algun lloc
// (?=.*\d)      → ha d'haver-hi almenys un dígit en algun lloc
// (?=.*[@$!%*?&]) → ha d'haver-hi almenys un caràcter especial
```

---

## Exemples pràctics

### Patró bàsic
```csharp
string pattern = "^a...e$";
// Coincideix amb paraules de 5 lletres que comencen per 'a' i acaben per 'e'

rg.Match("apple"); // ✓
rg.Match("angle"); // ✓
rg.Match("anglee"); // ✗ (té un caràcter extra)
```

---

### Validar nom de jugador (sense caràcters especials)
```csharp
string pattern = @"^[A-Za-z0-9]{3,10}$";
// Entre 3 i 10 caràcters, només lletres i números

rg.IsMatch("Player123"); // ✓
rg.IsMatch("Player_10"); // ✗ (conté guió baix)
```

---

### Validar nom de jugador (ha de començar per lletra)
```csharp
string pattern = @"^[A-Za-z][A-Za-z0-9_]{3,10}$";
// Primer caràcter: lletra. La resta: lletres, números o guió baix.

rg.IsMatch("Player_123"); // ✓
rg.IsMatch("0_123");      // ✗ (comença per número)
```

---

### Validar contrasenya segura
```csharp
string pattern = @"^(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$";
// Requisits: mínim 8 caràcters, almenys 1 majúscula, 1 dígit i 1 caràcter especial

rg.IsMatch("Hola!23");   // ✗ (menys de 8 caràcters)
rg.IsMatch("Hola!**23"); // ✓
```

---

### Filtrar paraules prohibides
```csharp
string pattern = @"\b(noob|hack|cheat|hacks)\b";
Regex rg = new Regex(pattern, RegexOptions.IgnoreCase);

string missatge = "This player is a noob and uses hacks.";

// Substituir per "****"
string censurat = rg.Replace(missatge, "****");
// → "This player is a **** and uses ****."

// Substituir per '*' del mateix nombre de lletres
string censuratLambda = rg.Replace(missatge, match => new string('*', match.Length));
// → "This player is a **** and uses *****."
```

> `\b` és molt important aquí: assegura que "hack" no coincideixi dins de "hacker" o "hackathon".

---

### Extreure puntuacions d'un text
```csharp
string pattern = @"Score:\s(\d+)";
string text = "Player1 - Score: 2500 | Player2 - Score: 1800";

// Només la primera coincidència
Match match = rg.Match(text);
Console.WriteLine(match.Groups[1].Value); // → "2500"

// Totes les coincidències
foreach (Match m in rg.Matches(text))
{
    Console.WriteLine(m.Groups[1].Value); // → "2500", "1800"
}
```

---

### Extreure múltiples estadístiques
```csharp
string log = "HP: 100 | Mana: 50 | Gold: 999";
string pattern = @"(\w+):\s(\d+)";

foreach (Match m in rg.Matches(log))
{
    Console.WriteLine($"{m.Groups[1].Value} -> {m.Groups[2].Value}");
}
// → HP -> 100
// → Mana -> 50
// → Gold -> 999
```

---

## El prefix `@` en els patrons

En C# s'acostuma a escriure els patrons amb `@` davant de les cometes:
```csharp
string pattern = @"^\d{3}-\d{4}$";  // ← recomanat
string pattern =  "^\\d{3}-\\d{4}$"; // ← equivalent, però cal escapar les barres
```

Amb `@` les barres invertides `\` s'escriuen soles i el patró és molt més llegible.

using System.Text.RegularExpressions;

public class Program
{
    public static void Main()
    {
        //Un regex és un patró que serveix pr buscar, validar o manipular text

        /*
         Per a què serveix?:
        -Validar dades: email, telèfons, contrasenyes, etc.
        -Buscar informació: trobar paraules, frases o patrons específics en un text.
        -Extreure dades: extreure informació específica d'un text, com ara dates, números o adreces.
        -Substituir text: reemplaçar parts d'un text que coincideixen amb un patró per un altre text.
         */

        /* Exemple de regex:
         ^ : indica l'inici d'una línia o cadena.
         a : representa el caràcter 'a'.
         ... : representa qualsevol caràcter (excepte el salt de línia) i es repeteix tres vegades.
         $ : indica el final d'una línia o cadena.
         */

        string pattern = "^a...e$"; //El patró busca paraules que comencen amb 'a', tenen tres caràcters més i acaben amb 'e'
        Regex rg = new Regex(pattern);

        Console.WriteLine(rg.Match("apple")); //Output: apple (coincideix amb el patró)
        Console.WriteLine(rg.Match("angle")); //Output: angle (coincideix amb el patró)
        Console.WriteLine(rg.Match("abcde")); //Output: abcde (coincideix amb el patró)
        Console.WriteLine(rg.Match("anglee")); //Output: anglee (no coincideix amb el patró perquè té un caràcter extra al final)
        Console.WriteLine(rg.Match("amplex")); //Output: amplex (no coincideix amb el patró perquè no acaba amb 'e')

        /*
         Caràcters especials:
         . : representa qualsevol caràcter (excepte el salt de línia).
         \d : representa qualsevol dígit (0-9).
         \w : representa qualsevol caràcter alfanumèric (lletres i dígits).
         \s : representa qualsevol caràcter d'espai (espai, tabulador, etc.).
         
        Quantificadors:
        * : (0 o més) coincideix amb zero o més repeticions del caràcter o grup anterior.
        + : (1 o més) coincideix amb una o més repeticiones del caràcter o grup anterior.
        ? : (opcional) coincideix con cero o una repetición del carácter o grupo anterior.
        {n}: coincideix amb exactament n repeticions del caràcter o grup anterior.
        {n,m}: coincideix almenys n i com a màxim m repeticions del caràcter o grup anterior.
         
        Match() vs IsMatch()

        rg.IsMatch("text")   // retorna true/false
        rg.Match("text")     // retorna informació (Match)   
        
        IsMatch → només valida (true/false)
        Match → permet accedir a la coincidencia i grups

         */

        //Validar nom de jugador
        string patterName = @"^[A-Za-z0-9]{3,10}$"; //La cadena ha de tenir entre 3 i 10 caràcters i només pot contenir lletres i números
        rg = new Regex(patterName);

        Console.WriteLine(rg.IsMatch("Player123")); //Output: True (coincideix amb el patró)
        Console.WriteLine(rg.IsMatch("09d")); //Output: True (coincideix amb el patró)
        Console.WriteLine(rg.IsMatch("Player_10")); //Output: False (no coincideix con el patró perquè conté un guió)

        //Validar nom de jugador
        string patterNameInitLetter = @"^[A-Za-z][A-Za-z0-9_]{3,10}$"; //La cadena ha de tenir entre 3 i 10 caràcters, ha de començar per una lletra i pot contenir lletres i números i guions baixos
        rg = new Regex(patterNameInitLetter);

        Console.WriteLine(rg.IsMatch("Player_123")); //Output: True (coincideix amb el patró)
        Console.WriteLine(rg.IsMatch("0_123")); //Output: False (no coincideix con el patró perquè no comença amb una letra)

        //Validar contrasenya
        /*
         ?= : lookahead positiu → assegura que el patró que segueix a continuació es compleixi sense incloure'l a la coincidència final
        té mínim 8 caràcters
        té almenys una majúscula
        té almenys un número
        té almenys un caràcter especial

        Descomposició del patró:
        ^ : indica inici de la cadena
        $ : indica final de la cadena
        ?= : assegura que ha d'existir una coincidència amb el patró que segueix a continuació
        .* : coincideix amb qualsevol caràcter (excepte salt de línia) i es repeteix zero o més vegades, permetent que hi hagi altres caràcters entre els requisits
        [A-Z] : coincideix amb qualsevol lletra majúscula
        [@$!%*?&] : caràcter especial entre els següents: @, $, !, %, *, ?, &
        [A-Za-z\d@$!%*?&] : coincideix amb qualsevol lletra (majúscula o minúscula), dígitS o caràcter especial
        {8,} : indica que la cadena ha de tenir almenys 8 caràcters (sense límit superior)
         */
        string patternPassword = @"^(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$"; // La cadena ha de tenir almenys 8 caràcters, almenys una lletra majúscula, almenys un dígit i almenys un caràcter especial

        rg = new Regex(patternPassword);

        Console.WriteLine(rg.IsMatch("Hola!23")); //Output: False (no coincideix amb el patró perquè no té 8 caràcters)
        Console.WriteLine(rg.IsMatch("Hola!**23")); //Output: True (coincideix amb el patró perquè té almenys 8 caràcters, almenys una lletra majúscula, almenys un dígit i almenys un caràcter especial)

        //Filtrar paraules prohibides
        // \b → límit de paraula (evita coincidències dins d'altres paraules)
        string patternForbiddenWords = @"\b(noob|hack|cheat|hacks)\b";
        rg = new Regex(patternForbiddenWords, RegexOptions.IgnoreCase); //Ignorar mayúsculas y minúsculas

        string missatge = "This player is a noob and uses hacks.";
        string censurat = rg.Replace(missatge, "****"); //Reemplaza les paraules prohibides per "****"

        string censuratLambda = rg.Replace(missatge, match => new string('*', match.Length)); //Reemplaza les paraules prohibides per una cadena de '*' del mateix llargada que la paraula original

        Console.WriteLine(censurat);
        Console.WriteLine(censuratLambda);

        //Extreure números d'una cadena

        /*Score: -> Text literal que precedeix al número que volem extreure
         \s -> Representa un espai en blanc que separa el text literal del número
         (\d+) -> grup de captura → un o més dígits . Els parèntesis són com una pinça: agafen només la part que ens interessa
        */

        string patternNumbers = @"Score:\s(\d+)"; //Busca un o més dígits consecutius

        rg = new Regex(patternNumbers);

        string text = "Player1 - Score: 2500 | Player2 - Score: 1800";

        /*
         Groups[0] vs Groups[1]
            Groups[0] → tot el match
            Groups[1] → primer grup capturat (el que està entre parèntesis)
         
        Match() → només la primera coincidència
        Matches() → totes les coincidències
         
         */

        Match match = rg.Match(text);

        if (match.Success) { Console.WriteLine(match.Groups[0].Value); }
        if (match.Success) { Console.WriteLine(match.Groups[1].Value); } // Clau important: Match() només agafa la PRIMERA

        MatchCollection matches = rg.Matches(text); //Per agafar totes les coincidències

        foreach (Match m in matches)
        {
            Console.WriteLine($"Score + valor -> {m.Groups[0].Value}"); //Agafa només el número (grup de captura)
            Console.WriteLine($"Només valor -> {m.Groups[1].Value}"); //Agafa només el número (grup de captura)
        }

        string log = "HP: 100 | Mana: 50 | Gold: 999";
        string patternStats = @"(\w+):\s(\d+)";

        rg = new Regex(patternStats);

        foreach (Match m in rg.Matches(log))
        {
            Console.WriteLine($"{m.Groups[1].Value} -> {m.Groups[2].Value}");
        }


    }
}
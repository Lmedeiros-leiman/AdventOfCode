using System;
using System.Globalization;
using System.IO;

//
//  Uma lista de grupos de Ids. em uma string separada por ','
//  cada grupo é separado por '-' que indica um intervalo de IDs.
//
//  Um id é inválido quando:
//  - Tiver um zeros no inicio do numero.
//  - Tiver sequencia numérica duplicada -> 6464 (2x 64), 55 (2x 5), 123123 (2x 123) etc.
//      - APENAS se tiver mais de duas repetições.
//
//  Encontrar todos os ids inválidos e soma-los para obter o resultado final.
//



string RawData = File.ReadAllLines("input.csv").First();

// Mapping for intelisense.
List<IdRange> idRanges = [.. RawData.Split(',')
    .Select(row => new IdRange(
        RawRange: row
        ))];


long sum = idRanges.Sum(range =>
{
    return range.InvalidSum;
});

Console.WriteLine(sum);

// Helper functions




public record IdRange
{
    public string First { get; init; }
    public long IntFirst { get; init; }
    public string Last { get; init; }
    public long IntLast { get; init; }

    public IdRange(string RawRange)
    {
        List<string> ranges = RawRange.Split('-').ToList();
        First = ranges[0];
        IntFirst = long.Parse(First);

        Last = ranges[1];
        IntLast = long.Parse(Last);
    }


    public long InvalidSum
    {
        get
        {
            long sum = 0;

            for (long i = IntFirst; i <= IntLast; i++)
            {
                string s = i.ToString();

                if (StringHasDuplicatedSequence(s))
                {
                    sum += i;
                }
            }

            return sum;
        }
    }

    public static bool StringHasDuplicatedSequence(string str)
    {
        int n = str.Length;

        // Try every possible base length
        for (int len = 1; len <= n / 2; len++)
        {
            // Length must divide evenly
            if (n % len != 0)
                continue;

            int repetitions = n / len;

            if (repetitions < 2)
                continue;

            var pattern = str.AsSpan(0, len);

            bool valid = true;

            for (int i = 1; i < repetitions; i++)
            {
                if (!str.AsSpan(i * len, len).SequenceEqual(pattern))
                {
                    valid = false;
                    break;
                }
            }

            if (valid)
                return true;
        }

        return false;
    }

    public static bool StringHasLeadingZero(string str) => str.StartsWith('0');

}



